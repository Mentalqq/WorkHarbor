namespace WorkHarbor.Identity.Application;

// Throws DuplicateAuthCredentialException / ConcurrencyConflictException for the store's constraint and row-version failures.
public interface IIdentityUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
