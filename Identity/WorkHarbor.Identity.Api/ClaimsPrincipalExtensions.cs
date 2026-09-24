using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using WorkHarbor.Identity.Application.Auth;

namespace WorkHarbor.Identity.Api;

public static class ClaimsPrincipalExtensions
{
    // Null rather than a throw: an accepted token with no usable subject is a bad credential (401), not a server fault.
    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var userId) ? userId : null;

    public static SessionIdentity? GetSessionIdentity(this ClaimsPrincipal principal)
    {
        var authCredentialClaim = principal.FindFirstValue(JwtSessionClaims.AuthCredentialId);
        var sessionClaim = principal.FindFirstValue(JwtSessionClaims.SessionId);

        return principal.GetUserId() is { } userId
            && Guid.TryParse(authCredentialClaim, out var authCredentialId)
            && Guid.TryParse(sessionClaim, out var sessionId)
            ? new SessionIdentity(userId, authCredentialId, sessionId)
            : null;
    }
}
