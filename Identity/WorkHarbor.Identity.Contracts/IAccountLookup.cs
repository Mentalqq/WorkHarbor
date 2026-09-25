namespace WorkHarbor.Identity.Contracts;

public interface IAccountLookup
{
    Task<AccountLookupResult?> FindAsync(Guid userId, CancellationToken cancellationToken);
}
