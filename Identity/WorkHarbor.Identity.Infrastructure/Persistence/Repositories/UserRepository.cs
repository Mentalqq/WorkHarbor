using Microsoft.EntityFrameworkCore;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly IdentityModuleDbContext _db;

    public UserRepository(IdentityModuleDbContext db)
    {
        _db = db;
    }

    public Task<UserEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<UserEntity?> FindByIdForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
        _db.Users.SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<UserEntity?> FindOldestByAuthCredentialAsync(Guid authCredentialId, CancellationToken cancellationToken) =>
        _db.Users.AsNoTracking()
            .Where(u => u.AuthCredentialId == authCredentialId)
            .OrderBy(u => u.CreatedAt).ThenBy(u => u.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<UserEntity?> FindOldestByAuthCredentialForUpdateAsync(Guid authCredentialId, CancellationToken cancellationToken) =>
        _db.Users
            .Where(u => u.AuthCredentialId == authCredentialId)
            .OrderBy(u => u.CreatedAt).ThenBy(u => u.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<UserEntity>> ListByAuthCredentialAsync(Guid authCredentialId, CancellationToken cancellationToken) =>
        await _db.Users.AsNoTracking()
            .Where(u => u.AuthCredentialId == authCredentialId)
            .OrderBy(u => u.CreatedAt).ThenBy(u => u.Id)
            .ToListAsync(cancellationToken);

    public Task<int> CountByAuthCredentialAsync(Guid authCredentialId, CancellationToken cancellationToken) =>
        _db.Users.CountAsync(u => u.AuthCredentialId == authCredentialId, cancellationToken);

    public void Add(UserEntity user) => _db.Users.Add(user);
}
