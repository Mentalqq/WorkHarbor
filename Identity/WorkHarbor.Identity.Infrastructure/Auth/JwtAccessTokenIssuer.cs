using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Identity.Infrastructure.Auth;

public sealed class JwtAccessTokenIssuer : IAccessTokenIssuer
{
    private readonly JwtOptions _options;
    private readonly IClock _clock;
    private readonly JsonWebTokenHandler _handler = new();

    public JwtAccessTokenIssuer(JwtOptions options, IClock clock)
    {
        _options = options;
        _clock = clock;
    }

    public string Issue(Guid userId, Guid authCredentialId, Guid sessionId)
    {
        var now = _clock.UtcNow;

        return _handler.CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtSessionClaims.AuthCredentialId, authCredentialId.ToString()),
                new Claim(JwtSessionClaims.SessionId, sessionId.ToString()),
            ]),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.AddMinutes(_options.AccessTokenMinutes),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey)), SecurityAlgorithms.HmacSha256),
        });
    }
}
