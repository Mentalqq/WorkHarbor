using System.Buffers.Text;
using System.Security.Cryptography;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Identity.Application.Auth;

// Stages the new refresh session on the unit of work; the calling use case owns the single SaveChanges.
public sealed class SessionIssuer
{
    private const int RefreshTokenByteLength = 32;

    private readonly IRefreshSessionRepository _sessions;
    private readonly IAccessTokenIssuer _accessTokens;
    private readonly SessionOptions _options;
    private readonly IClock _clock;

    public SessionIssuer(
        IRefreshSessionRepository sessions, IAccessTokenIssuer accessTokens, SessionOptions options, IClock clock)
    {
        _sessions = sessions;
        _accessTokens = accessTokens;
        _options = options;
        _clock = clock;
    }

    public SessionTokens IssueInNewFamily(UserEntity user) => IssueInFamily(user, Guid.CreateVersion7());

    public SessionTokens IssueInFamily(UserEntity user, Guid familyId)
    {
        var refreshToken = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(RefreshTokenByteLength));
        var expiresAt = _clock.UtcNow.AddDays(_options.RefreshTokenDays);

        var session = RefreshSessionEntity.Issue(user.Id, user.AuthCredentialId, familyId, refreshToken, expiresAt);
        _sessions.Add(session);

        return new SessionTokens(_accessTokens.Issue(user.Id, user.AuthCredentialId, session.Id), refreshToken);
    }
}
