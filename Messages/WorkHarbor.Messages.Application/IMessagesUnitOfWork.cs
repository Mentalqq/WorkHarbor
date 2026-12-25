namespace WorkHarbor.Messages.Application;

// Throws ConcurrencyConflictException for the store's unique-index and row-version failures.
public interface IMessagesUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken);
}
