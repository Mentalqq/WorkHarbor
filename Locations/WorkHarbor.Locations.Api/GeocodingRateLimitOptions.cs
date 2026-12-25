namespace WorkHarbor.Locations.Api;

public sealed class GeocodingRateLimitOptions
{
    public const string SectionName = "Locations:Geocoding";

    public int PerIpPerMinute { get; set; } = 20;

    public int MaxConcurrentPerIp { get; set; } = 3;
}
