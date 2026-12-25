namespace WorkHarbor.Locations.Infrastructure.Geocoding;

public sealed class GeocodingOptions
{
    public const string SectionName = "Locations:Geocoding";

    public required string BaseUrl { get; set; }

    // The provider's usage policy requires an identifying User-Agent.
    public required string UserAgent { get; set; }

    public int MinIntervalMs { get; set; } = 1100;

    public int MaxQueueLength { get; set; } = 8;
}
