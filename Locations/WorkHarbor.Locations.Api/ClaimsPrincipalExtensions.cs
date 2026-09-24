using System.Security.Claims;

namespace WorkHarbor.Locations.Api;

public static class ClaimsPrincipalExtensions
{
    // Identity issues the token and disables inbound claim mapping, so the subject stays "sub".
    private const string SubjectClaim = "sub";

    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(SubjectClaim), out var userId) ? userId : null;
}
