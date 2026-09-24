using WorkHarbor.Locations.Application.Resolve;

namespace WorkHarbor.Locations.Api;

public sealed record ReverseResponse(
    string CountryCode,
    bool IsSupportedCountry,
    Guid? CityId,
    string? CityName,
    string? RegionName,
    bool IsCityMatched,
    double? MatchDistanceKm,
    string? Address,
    string? PostalCode)
{
    public static ReverseResponse From(ResolvedAddress resolved) =>
        new(
            resolved.CountryCode,
            resolved.IsSupportedCountry,
            resolved.CityId,
            resolved.CityName,
            resolved.RegionName,
            resolved.IsCityMatched,
            resolved.MatchDistanceKm,
            resolved.Address,
            resolved.PostalCode);
}
