using WorkHarbor.Locations.Domain.Geo;

namespace WorkHarbor.Locations.Domain.Tests.Geo;

public class GeoDistanceTests
{
    [Fact]
    public void KmBetween_SamePoint_IsZero()
    {
        Assert.Equal(0, GeoDistance.KmBetween(49.84, 24.03, 49.84, 24.03));
    }

    [Fact]
    public void KmBetween_KyivToLviv_IsAboutFourHundredSixtyNineKm()
    {
        var km = GeoDistance.KmBetween(50.4501, 30.5234, 49.8397, 24.0297);

        Assert.InRange(km, 467, 471);
    }

    [Fact]
    public void KmBetween_LondonToParis_IsAboutThreeHundredFortyFourKm()
    {
        var km = GeoDistance.KmBetween(51.5074, -0.1278, 48.8566, 2.3522);

        Assert.InRange(km, 342, 346);
    }

    [Fact]
    public void KmBetween_OneDegreeOfLatitude_IsAboutOneHundredElevenKm()
    {
        Assert.InRange(GeoDistance.KmBetween(10, 20, 11, 20), 111.0, 111.4);
    }

    [Fact]
    public void KmBetween_IsSymmetric()
    {
        var forward = GeoDistance.KmBetween(30.04, 31.24, 50.45, 30.52);
        var backward = GeoDistance.KmBetween(50.45, 30.52, 30.04, 31.24);

        Assert.Equal(forward, backward, 9);
    }

    [Fact]
    public void KmBetween_AntipodalPoints_IsHalfTheCircumference()
    {
        var km = GeoDistance.KmBetween(0, 0, 0, 180);

        Assert.Equal(Math.PI * GeoDistance.EarthRadiusKm, km, 3);
    }
}
