using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Identity.Application.Auth;

// An access token outlives its session by up to its lifetime, so actions that mint new sessions must re-check the store.
public sealed class LiveSessionGuard
{
    private readonly IRefreshSessionRepository _sessions;
    private readonly IClock _clock;

    public LiveSessionGuard(IRefreshSessionRepository sessions, IClock clock)
    {
        _sessions = sessions;
        _clock = clock;
    }

    // A rotated session still counts as live: an access token minted before a refresh names the earlier row of the family.
    public async Task<RefreshSessionEntity> RequireAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _sessions.FindByIdAsync(sessionId, cancellationToken);
        if (session is null || session.IsRevoked || session.IsExpired(_clock.UtcNow))
            throw new SessionEndedException();

        return session;
    }
}
