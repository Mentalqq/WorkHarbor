using System.Security.Claims;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class ClaimsPrincipalExtensions
{
    // Identity issues the token and disables inbound claim mapping, so the subject stays "sub".
    private const string SubjectClaim = "sub";

    // Null rather than a throw: an accepted token with no usable subject is a bad credential (401), not a server fault.
    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(SubjectClaim), out var userId) ? userId : null;
}
