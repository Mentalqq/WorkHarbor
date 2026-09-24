namespace WorkHarbor.SharedKernel.Geo;

public static class GeoCoordinates
{
    public const double MaxLatitude = 90;
    public const double MaxLongitude = 180;

    public static bool IsValidLatitude(double latitude) => double.IsFinite(latitude) && Math.Abs(latitude) <= MaxLatitude;

    public static bool IsValidLongitude(double longitude) => double.IsFinite(longitude) && Math.Abs(longitude) <= MaxLongitude;
}
