namespace WorkHarbor.Bookings.Application;

// Throws ConcurrencyConflictException, BookingOverlapException or AnotherJobInProgressException for the store's refusals.
public interface IBookingsUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);

    // Each is one transaction, serialised per specialist (and per client): a check and the write after it cannot interleave.
    // The client's lock is taken before the specialist's wherever both are needed, so two requests cannot deadlock.
    Task ExecuteForClientAndSpecialistAsync(
        Guid clientUserId, Guid specialistId, Func<CancellationToken, Task> work, CancellationToken cancellationToken);

    Task ExecuteForSpecialistAsync(
        Guid specialistId, Func<CancellationToken, Task> work, CancellationToken cancellationToken);
}
