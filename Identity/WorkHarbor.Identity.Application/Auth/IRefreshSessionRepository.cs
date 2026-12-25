using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Application.Auth;

public interface IRefreshSessionRepository
{
    // Includes revoked sessions: a replayed token must be recognised as one, not as an unknown value.
    Task<RefreshSessionEntity?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    // Includes revoked sessions, so a family can still be resolved from a session that was already revoked.
    Task<RefreshSessionEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<RefreshSessionEntity>> FindLiveByFamilyAsync(Guid familyId, CancellationToken cancellationToken);

    void Add(RefreshSessionEntity session);

    void Revoke(RefreshSessionEntity session);

    // Hard delete by expiry alone: unexpired rotated or revoked rows are what reuse detection reads.
    Task<int> DeleteExpiredAsync(DateTime now, CancellationToken cancellationToken);
}
