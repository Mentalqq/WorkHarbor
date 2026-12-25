using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc.Filters;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Messages.Api;

// A filter, not a rate-limiter policy: the limiter middleware runs before authentication, so it has no user to count by.
public sealed class SendRateLimitFilter : IAsyncResourceFilter
{
    private readonly SendRateLimiter _limiter;
    private readonly IProblemDetailsService _problemDetailsService;

    public SendRateLimitFilter(SendRateLimiter limiter, IProblemDetailsService problemDetailsService)
    {
        _limiter = limiter;
        _problemDetailsService = problemDetailsService;
    }

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        // Resource filters run after authorization, so the subject is present.
        using var lease = _limiter.Acquire(context.HttpContext.User.GetUserId());
        if (lease.IsAcquired)
        {
            await next();
            return;
        }

        if (lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            ProblemResponse.SetRetryAfter(context.HttpContext, retryAfter);

        await ProblemResponse.WriteAsync(
            _problemDetailsService,
            context.HttpContext,
            StatusCodes.Status429TooManyRequests,
            "Too many requests.",
            "Too many messages. Try again in a moment.");
    }
}
