using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using WorkHarbor.Identity.Application.Otp;

namespace WorkHarbor.Identity.Api;

// A configure class, not an AddRateLimiter lambda: the limits come from injected config resolved after the host's configuration is final.
internal sealed class ConfigureRateLimitPolicies : IConfigureOptions<RateLimiterOptions>
{
    // RemoteIpAddress is null for some transports (e.g. the in-memory test server); those callers share one bucket.
    private const string UnknownAddressPartition = "unknown";

    private readonly RateLimitingOptions _limits;

    public ConfigureRateLimitPolicies(IOptions<RateLimitingOptions> limits) => _limits = limits.Value;

    public void Configure(RateLimiterOptions options)
    {
        options.AddPolicy(RateLimitPolicies.OtpRequest, context => PerIp(context, _limits.OtpRequestPerIpLimit));
        options.AddPolicy(RateLimitPolicies.OtpVerify, context => PerIp(context, _limits.OtpVerifyPerIpLimit));
    }

    private RateLimitPartition<string> PerIp(HttpContext context, int permitLimit) =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? UnknownAddressPartition,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = TimeSpan.FromMinutes(_limits.IpWindowMinutes),
                QueueLimit = 0,
            });
}
