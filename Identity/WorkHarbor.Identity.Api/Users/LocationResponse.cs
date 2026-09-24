using WorkHarbor.Identity.Application.Users;

namespace WorkHarbor.Identity.Api.Users;

public sealed record LocationResponse(
    string CountryCode,
    string City,
    string? Region,
    string Address,
    double Latitude,
    double Longitude,
    string? PostalCode,
    bool IsAddressPrivate)
{
    public static LocationResponse From(UserLocation location) =>
        new(
            location.CountryCode,
            location.City,
            location.Region,
            location.Address,
            location.Latitude,
            location.Longitude,
            location.PostalCode,
            location.IsAddressPrivate);
}
