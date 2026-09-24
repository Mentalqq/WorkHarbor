using System.Text.Json.Serialization;

namespace WorkHarbor.Locations.Infrastructure.Geocoding;

// An unaddressable point comes back as HTTP 200 with only "error" set.
public sealed record NominatimReverseResponse(
    [property: JsonPropertyName("error")] string? Error,
    [property: JsonPropertyName("address")] NominatimAddress? Address);
