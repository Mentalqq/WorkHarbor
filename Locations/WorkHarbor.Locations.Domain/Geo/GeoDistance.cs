namespace WorkHarbor.Locations.Domain.Geo;

public static class GeoDistance
{
    public const double EarthRadiusKm = 6371.0088;

    public const double KmPerDegreeOfLatitude = 111.32;

    public static double KmBetween(double latitudeA, double longitudeA, double latitudeB, double longitudeB)
    {
        var deltaLatitude = ToRadians(latitudeB - latitudeA);
        var deltaLongitude = ToRadians(longitudeB - longitudeA);

        var a = Math.Pow(Math.Sin(deltaLatitude / 2), 2)
            + Math.Cos(ToRadians(latitudeA)) * Math.Cos(ToRadians(latitudeB)) * Math.Pow(Math.Sin(deltaLongitude / 2), 2);

        return 2 * EarthRadiusKm * Math.Asin(Math.Min(1, Math.Sqrt(a)));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}
