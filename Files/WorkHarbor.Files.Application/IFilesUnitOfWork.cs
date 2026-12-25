namespace WorkHarbor.Files.Application;

// Throws ConcurrencyConflictException for the store's row-version failure.
public interface IFilesUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
