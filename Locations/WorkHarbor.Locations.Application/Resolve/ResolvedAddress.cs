namespace WorkHarbor.Locations.Application.Resolve;

public sealed record ResolvedAddress(
    string CountryCode,
    bool IsSupportedCountry,
    Guid? CityId,
    string? CityName,
    string? RegionName,
    bool IsCityMatched,
    double? MatchDistanceKm,
    string? Address,
    string? PostalCode);
