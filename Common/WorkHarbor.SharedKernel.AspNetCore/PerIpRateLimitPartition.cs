using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class PerIpRateLimitPartition
{
    // RemoteIpAddress is null for some transports (e.g. the in-memory test server); those callers share one bucket.
    private const string UnknownAddressPartition = "unknown";

    public static RateLimitPartition<string> FixedWindow(HttpContext context, int permitLimit, TimeSpan window) =>
        RateLimitPartition.GetFixedWindowLimiter(Key(context), _ => WindowOptions(permitLimit, window));

    public static RateLimitPartition<string> FixedWindowWithConcurrency(
        HttpContext context, int permitLimit, TimeSpan window, int maxConcurrent) =>
        RateLimitPartition.Get<string>(Key(context), _ =>
        {
            var options = WindowOptions(permitLimit, window);
            // The partitioned limiter replenishes it through the wrapper; a timer of its own would be redundant.
            options.AutoReplenishment = false;

            return new ConcurrencyBoundedWindowLimiter(options, maxConcurrent);
        });

    private static string Key(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? UnknownAddressPartition;

    private static FixedWindowRateLimiterOptions WindowOptions(int permitLimit, TimeSpan window) =>
        new()
        {
            PermitLimit = permitLimit,
            Window = window,
            QueueLimit = 0,
        };
}
