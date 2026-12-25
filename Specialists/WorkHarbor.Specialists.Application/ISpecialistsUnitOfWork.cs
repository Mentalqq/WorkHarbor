namespace WorkHarbor.Specialists.Application;

// Throws ProfileAlreadyExistsException / ConcurrencyConflictException for the store's unique-index and row-version failures.
public interface ISpecialistsUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
