using System.Security.Claims;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api;

public static class SessionIdentityExtensions
{
    public static SessionIdentity? GetSessionIdentity(this ClaimsPrincipal principal)
    {
        var authCredentialClaim = principal.FindFirstValue(JwtSessionClaims.AuthCredentialId);
        var sessionClaim = principal.FindFirstValue(JwtSessionClaims.SessionId);

        return principal.HasUserId()
            && Guid.TryParse(authCredentialClaim, out var authCredentialId)
            && Guid.TryParse(sessionClaim, out var sessionId)
            ? new SessionIdentity(principal.GetUserId(), authCredentialId, sessionId)
            : null;
    }
}
