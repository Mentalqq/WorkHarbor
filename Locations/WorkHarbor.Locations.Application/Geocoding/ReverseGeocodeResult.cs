namespace WorkHarbor.Locations.Application.Geocoding;

public sealed record ReverseGeocodeResult(
    string CountryCode,
    string? Locality,
    string? State,
    string? Road,
    string? HouseNumber,
    string? PostalCode);
