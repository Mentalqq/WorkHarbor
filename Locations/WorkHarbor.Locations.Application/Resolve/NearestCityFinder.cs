using WorkHarbor.Locations.Domain.Geo;

namespace WorkHarbor.Locations.Application.Resolve;

public static class NearestCityFinder
{
    // Equal distances resolve by name then id, so the answer never depends on the store's row order.
    public static CityMatch? FindNearest(
        IEnumerable<CityCandidate> candidates, double latitude, double longitude, double maxDistanceKm) =>
        candidates
            .Select(city => new CityMatch(city, GeoDistance.KmBetween(latitude, longitude, city.Latitude, city.Longitude)))
            .Where(match => match.DistanceKm <= maxDistanceKm)
            .OrderBy(match => match.DistanceKm)
            .ThenBy(match => match.City.CityName, StringComparer.Ordinal)
            .ThenBy(match => match.City.CityId)
            .FirstOrDefault();
}
