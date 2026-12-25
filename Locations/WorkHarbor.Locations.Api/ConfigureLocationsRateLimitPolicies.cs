using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Locations.Api;

internal sealed class ConfigureLocationsRateLimitPolicies : IConfigureOptions<RateLimiterOptions>
{
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    private readonly GeocodingRateLimitOptions _limits;

    public ConfigureLocationsRateLimitPolicies(IOptions<GeocodingRateLimitOptions> limits) => _limits = limits.Value;

    public void Configure(RateLimiterOptions options) =>
        options.AddPolicy(
            LocationsRateLimitPolicies.Geocoding,
            context => PerIpRateLimitPartition.FixedWindowWithConcurrency(
                context, _limits.PerIpPerMinute, Window, _limits.MaxConcurrentPerIp));
}
