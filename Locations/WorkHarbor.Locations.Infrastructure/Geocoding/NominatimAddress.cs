using System.Text.Json.Serialization;

namespace WorkHarbor.Locations.Infrastructure.Geocoding;

public sealed record NominatimAddress(
    [property: JsonPropertyName("country_code")] string? CountryCode,
    [property: JsonPropertyName("road")] string? Road,
    [property: JsonPropertyName("house_number")] string? HouseNumber,
    [property: JsonPropertyName("postcode")] string? PostalCode,
    [property: JsonPropertyName("state")] string? State,
    [property: JsonPropertyName("city")] string? City,
    [property: JsonPropertyName("town")] string? Town,
    [property: JsonPropertyName("village")] string? Village,
    [property: JsonPropertyName("municipality")] string? Municipality,
    [property: JsonPropertyName("county")] string? County)
{
    public string? Locality => new[] { City, Town, Village, Municipality, County }
        .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();
}
