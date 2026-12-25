namespace WorkHarbor.Locations.Application.Resolve;

public sealed record CityCandidate(Guid CityId, string CityName, string RegionName, double Latitude, double Longitude);
