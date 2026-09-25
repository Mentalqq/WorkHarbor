namespace WorkHarbor.Notifications.Application;

// Throws ConcurrencyConflictException for the store's unique-index and row-version failures.
public interface INotificationsUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
