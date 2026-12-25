using Microsoft.EntityFrameworkCore;
using Npgsql;
using WorkHarbor.Bookings.Application;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Infrastructure.Persistence.Configurations;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Bookings.Infrastructure.Persistence;

public sealed class BookingsUnitOfWork : IBookingsUnitOfWork
{
    private const int ClientLockSpace = 1;
    private const int SpecialistLockSpace = 2;

    private readonly BookingsModuleDbContext _db;

    public BookingsUnitOfWork(BookingsModuleDbContext db)
    {
        _db = db;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesTranslatingConflictsAsync(
                cancellationToken,
                (BookingEntityConfiguration.OneJobInProgressIndexName, _ => new AnotherJobInProgressException()));
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ExclusionViolation, ConstraintName: BookingOverlapConstraint.Name,
        })
        {
            _db.ChangeTracker.Clear();
            throw new BookingOverlapException();
        }
    }

    public Task ExecuteForSpecialistAsync(
        Guid specialistId, Func<CancellationToken, Task> work, CancellationToken cancellationToken) =>
        ExecuteLockedAsync([(SpecialistLockSpace, specialistId)], work, cancellationToken);

    public Task ExecuteForClientAndSpecialistAsync(
        Guid clientUserId, Guid specialistId, Func<CancellationToken, Task> work, CancellationToken cancellationToken) =>
        ExecuteLockedAsync(
            [(ClientLockSpace, clientUserId), (SpecialistLockSpace, specialistId)], work, cancellationToken);

    // Advisory locks held to the end of the transaction, taken in the order given. Without the specialist's one,
    // parallel inserts into one range can deadlock instead of failing cleanly.
    private async Task ExecuteLockedAsync(
        IReadOnlyList<(int Space, Guid Id)> locks,
        Func<CancellationToken, Task> work,
        CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        foreach (var (space, id) in locks)
        {
            var key = id.ToString();
            await _db.Database.ExecuteSqlAsync(
                $"SELECT pg_advisory_xact_lock({space}, hashtext({key}))", cancellationToken);
        }

        await work(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
}
