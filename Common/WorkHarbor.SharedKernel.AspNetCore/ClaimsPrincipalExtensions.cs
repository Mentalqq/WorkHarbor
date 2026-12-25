using System.Security.Claims;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class ClaimsPrincipalExtensions
{
    // Identity issues the token and disables inbound claim mapping, so the subject stays "sub".
    private const string SubjectClaim = "sub";

    public static bool HasUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(SubjectClaim), out var userId) && userId != Guid.Empty;

    // Only for authorized endpoints: JWT validation already refused a token without a usable subject.
    public static Guid GetUserId(this ClaimsPrincipal principal) =>
        principal.HasUserId() && Guid.TryParse(principal.FindFirstValue(SubjectClaim), out var userId)
            ? userId
            : throw new InvalidOperationException("The caller has no user id.");
}
