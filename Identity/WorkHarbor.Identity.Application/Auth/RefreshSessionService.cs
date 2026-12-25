using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Identity.Application.Auth;

public sealed class RefreshSessionService
{
    private readonly IRefreshSessionRepository _sessions;
    private readonly IUserRepository _users;
    private readonly IAuthCredentialRepository _credentials;
    private readonly SessionIssuer _issuer;
    private readonly SessionRevoker _revoker;
    private readonly IIdentityUnitOfWork _unitOfWork;
    private readonly SessionOptions _options;
    private readonly IClock _clock;

    public RefreshSessionService(
        IRefreshSessionRepository sessions,
        IUserRepository users,
        IAuthCredentialRepository credentials,
        SessionIssuer issuer,
        SessionRevoker revoker,
        IIdentityUnitOfWork unitOfWork,
        SessionOptions options,
        IClock clock)
    {
        _sessions = sessions;
        _users = users;
        _credentials = credentials;
        _issuer = issuer;
        _revoker = revoker;
        _unitOfWork = unitOfWork;
        _options = options;
        _clock = clock;
    }

    public async Task<AuthenticatedSession> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;

        var session = await _sessions.FindByTokenHashAsync(RefreshSessionEntity.HashToken(refreshToken), cancellationToken);
        if (session is null || session.IsRevoked || session.IsExpired(now))
            throw new InvalidRefreshTokenException();

        if (session.IsRotated)
        {
            await RevokeFamilyUnlessWithinGraceAsync(session, now, cancellationToken);
            throw new InvalidRefreshTokenException();
        }

        // Re-checked against the store so a deleted account still holding a valid refresh token cannot keep minting sessions.
        var user = await _users.FindByIdAsync(session.UserId, cancellationToken)
            ?? throw new InvalidRefreshTokenException();
        var credential = await _credentials.FindByIdAsync(session.AuthCredentialId, cancellationToken)
            ?? throw new InvalidRefreshTokenException();

        session.MarkRotated(now);
        var tokens = _issuer.IssueInFamily(user, session.FamilyId);
        await SaveTreatingConflictAsInvalidAsync(cancellationToken);

        return new AuthenticatedSession(tokens, UserProfile.From(user, credential));
    }

    // A rotated token replayed inside the grace window is a client double-fire, not theft: refuse it and keep the family.
    private async Task RevokeFamilyUnlessWithinGraceAsync(
        RefreshSessionEntity rotated, DateTime now, CancellationToken cancellationToken)
    {
        if (rotated.WasRotatedWithin(TimeSpan.FromSeconds(_options.RotationReuseGraceSeconds), now))
            return;

        await _revoker.RevokeFamilyAsync(rotated.FamilyId, cancellationToken);
        await SaveTreatingConflictAsInvalidAsync(cancellationToken);
    }

    // A row-version conflict means a concurrent refresh already won; the loser is refused like a grace-window replay.
    private async Task SaveTreatingConflictAsInvalidAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            throw new InvalidRefreshTokenException();
        }
    }
}
