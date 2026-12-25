using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api;

// A configure class, not an AddRateLimiter lambda: the limits come from injected config resolved after the host's configuration is final.
internal sealed class ConfigureRateLimitPolicies : IConfigureOptions<RateLimiterOptions>
{
    private readonly RateLimitingOptions _limits;

    public ConfigureRateLimitPolicies(IOptions<RateLimitingOptions> limits) => _limits = limits.Value;

    public void Configure(RateLimiterOptions options)
    {
        options.AddPolicy(RateLimitPolicies.OtpRequest, context => PerIp(context, _limits.OtpRequestPerIpLimit));
        options.AddPolicy(RateLimitPolicies.OtpVerify, context => PerIp(context, _limits.OtpVerifyPerIpLimit));
        options.AddPolicy(RateLimitPolicies.ExternalSignIn, context => PerIp(context, _limits.ExternalSignInPerIpLimit));
        options.AddPolicy(RateLimitPolicies.Refresh, context => PerIp(context, _limits.RefreshPerIpLimit));
    }

    private RateLimitPartition<string> PerIp(HttpContext context, int permitLimit) =>
        PerIpRateLimitPartition.FixedWindow(context, permitLimit, TimeSpan.FromMinutes(_limits.IpWindowMinutes));
}
