namespace WorkHarbor.Identity.Contracts;

public interface IAccountLookup
{
    Task<AccountLookupResult?> FindAsync(Guid userId, CancellationToken cancellationToken);

    // Unknown ids are absent from the result.
    Task<IReadOnlyDictionary<Guid, AccountCard>> FindManyAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);

    Task<AccountAddress?> FindAddressAsync(Guid userId, CancellationToken cancellationToken);
}
