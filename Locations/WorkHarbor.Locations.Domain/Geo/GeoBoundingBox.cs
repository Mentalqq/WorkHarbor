using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.Locations.Domain.Geo;

public sealed record GeoBoundingBox(double MinLatitude, double MaxLatitude, double MinLongitude, double MaxLongitude)
{
    // Never narrower than the circle of that radius; no antimeridian wrap - the box is only a store pre-filter.
    public static GeoBoundingBox Around(double latitude, double longitude, double radiusKm)
    {
        var latitudeDelta = radiusKm / GeoDistance.KmPerDegreeOfLatitude;
        var cosLatitude = Math.Cos(latitude * Math.PI / 180);
        var longitudeDelta = cosLatitude < 1e-6
            ? GeoCoordinates.MaxLongitude
            : radiusKm / (GeoDistance.KmPerDegreeOfLatitude * cosLatitude);

        var minLongitude = longitudeDelta >= GeoCoordinates.MaxLongitude
            ? -GeoCoordinates.MaxLongitude
            : Math.Max(-GeoCoordinates.MaxLongitude, longitude - longitudeDelta);
        var maxLongitude = longitudeDelta >= GeoCoordinates.MaxLongitude
            ? GeoCoordinates.MaxLongitude
            : Math.Min(GeoCoordinates.MaxLongitude, longitude + longitudeDelta);

        return new GeoBoundingBox(
            Math.Max(-GeoCoordinates.MaxLatitude, latitude - latitudeDelta),
            Math.Min(GeoCoordinates.MaxLatitude, latitude + latitudeDelta),
            minLongitude,
            maxLongitude);
    }
}
