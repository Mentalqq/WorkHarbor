using WorkHarbor.Locations.Application.Geocoding;

namespace WorkHarbor.Locations.Api;

public sealed record AddressMatchResponse(string Label, double Latitude, double Longitude)
{
    public static AddressMatchResponse From(GeocodeMatch match) => new(match.Label, match.Latitude, match.Longitude);
}
