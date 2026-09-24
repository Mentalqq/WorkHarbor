using WorkHarbor.Locations.Domain.Geo;

namespace WorkHarbor.Locations.Domain.Tests.Geo;

public class GeoBoundingBoxTests
{
    [Fact]
    public void Around_MidLatitude_ContainsEveryPointWithinTheRadius()
    {
        var box = GeoBoundingBox.Around(49.84, 24.03, 25);

        foreach (var bearing in Enumerable.Range(0, 36).Select(step => step * 10 * Math.PI / 180))
        {
            var (latitude, longitude) = PointAt(49.84, 24.03, 24.9, bearing);

            Assert.InRange(latitude, box.MinLatitude, box.MaxLatitude);
            Assert.InRange(longitude, box.MinLongitude, box.MaxLongitude);
        }
    }

    [Fact]
    public void Around_NearThePole_ClampsToValidCoordinates()
    {
        var box = GeoBoundingBox.Around(89.9, 10, 100);

        Assert.Equal(90, box.MaxLatitude);
        Assert.Equal(-180, box.MinLongitude);
        Assert.Equal(180, box.MaxLongitude);
    }

    [Fact]
    public void Around_NearTheAntimeridian_ClampsInsteadOfWrapping()
    {
        var box = GeoBoundingBox.Around(0, 179.9, 50);

        Assert.Equal(180, box.MaxLongitude);
    }

    // Flat-earth offset good enough at 25 km; the box keeps a margin over the exact circle.
    private static (double Latitude, double Longitude) PointAt(double latitude, double longitude, double km, double bearing) =>
        (latitude + km * Math.Cos(bearing) / GeoDistance.KmPerDegreeOfLatitude,
         longitude + km * Math.Sin(bearing) / (GeoDistance.KmPerDegreeOfLatitude * Math.Cos(latitude * Math.PI / 180)));
}
