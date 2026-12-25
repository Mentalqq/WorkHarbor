using Microsoft.EntityFrameworkCore;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Repositories;

// Reads are tracked: every caller rotates or revokes the sessions it loads.
public sealed class RefreshSessionRepository : IRefreshSessionRepository
{
    private readonly IdentityModuleDbContext _db;

    public RefreshSessionRepository(IdentityModuleDbContext db)
    {
        _db = db;
    }

    public Task<RefreshSessionEntity?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        _db.RefreshSessions.IgnoreQueryFilters().SingleOrDefaultAsync(s => s.TokenHash == tokenHash, cancellationToken);

    public Task<RefreshSessionEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _db.RefreshSessions.IgnoreQueryFilters().SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task<IReadOnlyList<RefreshSessionEntity>> FindLiveByFamilyAsync(Guid familyId, CancellationToken cancellationToken) =>
        await _db.RefreshSessions.Where(s => s.FamilyId == familyId).ToListAsync(cancellationToken);

    public void Add(RefreshSessionEntity session) => _db.RefreshSessions.Add(session);

    // Remove is a soft delete here: BaseEntityStamping turns it into DeletedAt on SaveChanges.
    public void Revoke(RefreshSessionEntity session) => _db.RefreshSessions.Remove(session);

    public Task<int> DeleteExpiredAsync(DateTime now, CancellationToken cancellationToken) =>
        _db.RefreshSessions.IgnoreQueryFilters().Where(s => s.ExpiresAt <= now).ExecuteDeleteAsync(cancellationToken);
}
