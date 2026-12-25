using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.Bookings.Domain.Rules;

namespace WorkHarbor.Bookings.Infrastructure.Persistence.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly BookingsModuleDbContext _db;

    public BookingRepository(BookingsModuleDbContext db)
    {
        _db = db;
    }

    public Task<BookingEntity?> FindAsync(Guid bookingId, CancellationToken cancellationToken) =>
        _db.Bookings.AsNoTracking().SingleOrDefaultAsync(b => b.Id == bookingId, cancellationToken);

    public Task<BookingEntity?> FindForUpdateAsync(Guid bookingId, CancellationToken cancellationToken) =>
        _db.Bookings.SingleOrDefaultAsync(b => b.Id == bookingId, cancellationToken);

    public void Add(BookingEntity booking) => _db.Bookings.Add(booking);

    public async Task<(IReadOnlyList<BookingEntity> Items, int Total)> ListAsync(
        Guid userId, BookingRole role, BookingGroup group, int page, int pageSize, DateTime now,
        CancellationToken cancellationToken)
    {
        var mine = _db.Bookings.AsNoTracking().Where(role == BookingRole.Client
            ? b => b.ClientUserId == userId
            : b => b.SpecialistUserId == userId);
        var inGroup = mine.Where(InGroup(group, now));

        var ordered = group == BookingGroup.Past
            ? inGroup.OrderByDescending(b => b.StartsAt).ThenByDescending(b => b.Id)
            : inGroup.OrderBy(b => b.StartsAt).ThenBy(b => b.Id);

        var total = await inGroup.CountAsync(cancellationToken);
        var items = await ordered.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<IReadOnlyList<BookingEntity>> ListBlockingAsync(
        Guid specialistId, DateTime rangeStart, DateTime rangeEnd, DateTime now, CancellationToken cancellationToken)
    {
        var notStartedCutoff = BookingRules.NotStartedCutoff(now);

        return await _db.Bookings.AsNoTracking()
            .Where(b => b.SpecialistId == specialistId && b.StartsAt < rangeEnd && b.EndsAt > rangeStart)
            .Where(b => BookingRules.BlockingStatuses.Contains(b.Status))
            .Where(b => !(b.Status == BookingStatus.Held && b.ExpiresAt <= now))
            .Where(b => !(b.Status == BookingStatus.Confirmed && b.EndsAt <= notStartedCutoff))
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountOpenHoldsAsync(Guid clientUserId, DateTime now, CancellationToken cancellationToken) =>
        _db.Bookings.CountAsync(
            b => b.ClientUserId == clientUserId && b.Status == BookingStatus.Held && b.ExpiresAt > now,
            cancellationToken);

    public Task ExpireOverdueHoldsAsync(Guid specialistId, DateTime now, CancellationToken cancellationToken) =>
        ExpireAsync(_db.Bookings.Where(b => b.SpecialistId == specialistId), now, cancellationToken);

    public Task<int> ExpireAllOverdueHoldsAsync(DateTime now, CancellationToken cancellationToken) =>
        ExpireAsync(_db.Bookings, now, cancellationToken);

    public Task<int> MarkAllNotStartedAsync(DateTime now, CancellationToken cancellationToken)
    {
        var cutoff = BookingRules.NotStartedCutoff(now);

        return _db.Bookings
            .Where(b => b.Status == BookingStatus.Confirmed && b.EndsAt <= cutoff)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(b => b.Status, BookingStatus.NotStarted)
                    .SetProperty(b => b.UpdatedAt, now),
                cancellationToken);
    }

    public Task<bool> HasJobInProgressAsync(Guid specialistUserId, CancellationToken cancellationToken) =>
        _db.Bookings.AnyAsync(
            b => b.SpecialistUserId == specialistUserId && b.Status == BookingStatus.InProgress, cancellationToken);

    // ExecuteUpdate bypasses the save-time stamping, so UpdatedAt is set here.
    private static Task<int> ExpireAsync(
        IQueryable<BookingEntity> bookings, DateTime now, CancellationToken cancellationToken) =>
        bookings
            .Where(b => b.Status == BookingStatus.Held && b.ExpiresAt <= now)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(b => b.Status, BookingStatus.Expired)
                    .SetProperty(b => b.UpdatedAt, now),
                cancellationToken);

    private static Expression<Func<BookingEntity, bool>> InGroup(BookingGroup group, DateTime now)
    {
        var notStartedCutoff = BookingRules.NotStartedCutoff(now);

        return group switch
        {
            BookingGroup.Requests => b => b.Status == BookingStatus.Held && b.ExpiresAt > now,
            BookingGroup.Upcoming => b => (b.Status == BookingStatus.Confirmed && b.EndsAt > notStartedCutoff)
                || b.Status == BookingStatus.InProgress,
            _ => b => (b.Status != BookingStatus.Held && b.Status != BookingStatus.Confirmed && b.Status != BookingStatus.InProgress)
                || (b.Status == BookingStatus.Held && b.ExpiresAt <= now)
                || (b.Status == BookingStatus.Confirmed && b.EndsAt <= notStartedCutoff),
        };
    }
}
