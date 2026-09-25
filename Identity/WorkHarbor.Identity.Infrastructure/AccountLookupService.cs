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
}
