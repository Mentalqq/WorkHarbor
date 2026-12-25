using System.Text.Json.Serialization;

namespace WorkHarbor.Locations.Infrastructure.Geocoding;

// Nominatim serialises lat/lon as strings.
public sealed record NominatimSearchItem(
    [property: JsonPropertyName("display_name")] string? DisplayName,
    [property: JsonPropertyName("lat")] string? Latitude,
    [property: JsonPropertyName("lon")] string? Longitude);
