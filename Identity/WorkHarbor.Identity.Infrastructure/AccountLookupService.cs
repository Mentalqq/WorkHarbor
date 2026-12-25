using Microsoft.EntityFrameworkCore;
using WorkHarbor.Identity.Contracts;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Infrastructure.Persistence;

namespace WorkHarbor.Identity.Infrastructure;

public sealed class AccountLookupService : IAccountLookup
{
    private readonly IdentityModuleDbContext _db;

    public AccountLookupService(IdentityModuleDbContext db)
    {
        _db = db;
    }

    public Task<AccountLookupResult?> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        _db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new AccountLookupResult(
                u.Id, u.FullName, u.Role == Role.Specialist, u.PhotoFileId != null || u.ExternalPhotoUrl != null))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, AccountCard>> FindManyAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
            return new Dictionary<Guid, AccountCard>();

        return await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new AccountCard(u.Id, u.FullName, u.PhotoFileId, u.ExternalPhotoUrl))
            .ToDictionaryAsync(card => card.UserId, cancellationToken);
    }

    public Task<AccountAddress?> FindAddressAsync(Guid userId, CancellationToken cancellationToken) =>
        _db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.Location == null ? null : new AccountAddress(u.Location.City, u.Location.Address))
            .SingleOrDefaultAsync(cancellationToken);
}
