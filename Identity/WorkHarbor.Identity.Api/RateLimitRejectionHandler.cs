using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api;

public static class RateLimitRejectionHandler
{
    public static async ValueTask WriteAsync(OnRejectedContext context, CancellationToken cancellationToken)
    {
        var httpContext = context.HttpContext;

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            ProblemResponse.SetRetryAfter(httpContext, retryAfter);

        await ProblemResponse.WriteAsync(
            httpContext.RequestServices.GetRequiredService<IProblemDetailsService>(),
            httpContext,
            StatusCodes.Status429TooManyRequests,
            "Too many requests.",
            "Too many requests. Try again later.");
    }
}
