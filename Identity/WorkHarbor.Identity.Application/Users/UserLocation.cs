using WorkHarbor.Identity.Domain.ValueObjects;

namespace WorkHarbor.Identity.Application.Users;

public sealed record UserLocation(
    string CountryCode,
    string City,
    string? Region,
    string Address,
    double Latitude,
    double Longitude,
    string? PostalCode,
    bool IsAddressPrivate)
{
    public static UserLocation? From(Location? location) =>
        location is null
            ? null
            : new UserLocation(
                location.CountryCode,
                location.City,
                location.Region,
                location.Address,
                location.Latitude,
                location.Longitude,
                location.PostalCode,
                location.IsAddressPrivate);
}
