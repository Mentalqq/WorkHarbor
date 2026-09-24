using WorkHarbor.Locations.Application.Resolve;

namespace WorkHarbor.Locations.Application.Tests.Resolve;

public class NearestCityFinderTests
{
    private const double MaxKm = 25;

    private static CityCandidate City(string name, double latitude, double longitude, Guid? id = null) =>
        new(id ?? Guid.CreateVersion7(), name, "Some Oblast", latitude, longitude);

    [Fact]
    public void FindNearest_CityInsideTheRadius_ReturnsItWithItsDistance()
    {
        var vinnytsia = City("Vinnytsia", 49.2331, 28.4682);

        var match = NearestCityFinder.FindNearest([vinnytsia], 49.2400, 28.4700, MaxKm);

        Assert.NotNull(match);
        Assert.Equal(vinnytsia, match.City);
        Assert.InRange(match.DistanceKm, 0.5, 1.2);
    }

    [Fact]
    public void FindNearest_OnlyCitiesOutsideTheRadius_ReturnsNull()
    {
        var lviv = City("Lviv", 49.8397, 24.0297);

        var match = NearestCityFinder.FindNearest([lviv], 49.2331, 28.4682, MaxKm);

        Assert.Null(match);
    }

    [Fact]
    public void FindNearest_NoCandidates_ReturnsNull()
    {
        Assert.Null(NearestCityFinder.FindNearest([], 49.2331, 28.4682, MaxKm));
    }

    [Fact]
    public void FindNearest_SeveralInsideTheRadius_PicksTheClosest()
    {
        var far = City("Far", 49.30, 28.47);
        var near = City("Near", 49.24, 28.47);

        var match = NearestCityFinder.FindNearest([far, near], 49.2331, 28.4682, MaxKm);

        Assert.NotNull(match);
        Assert.Equal("Near", match.City.CityName);
    }

    [Fact]
    public void FindNearest_CityExactlyAtTheRadiusEdge_IsStillMatched()
    {
        var city = City("Edge", 49.2331, 28.6);
        var measured = NearestCityFinder.FindNearest([city], 49.2331, 28.4682, 1000);
        Assert.NotNull(measured);

        var match = NearestCityFinder.FindNearest([city], 49.2331, 28.4682, measured.DistanceKm);

        Assert.NotNull(match);
    }

    [Fact]
    public void FindNearest_EqualDistance_PicksTheAlphabeticallyFirstNameRegardlessOfOrder()
    {
        var north = City("Bravo", 50.25, 30.0);
        var south = City("Alpha", 49.75, 30.0);
        var point = (Latitude: 50.0, Longitude: 30.0);

        var forward = NearestCityFinder.FindNearest([north, south], point.Latitude, point.Longitude, 100);
        var backward = NearestCityFinder.FindNearest([south, north], point.Latitude, point.Longitude, 100);

        Assert.NotNull(forward);
        Assert.NotNull(backward);
        Assert.Equal("Alpha", forward.City.CityName);
        Assert.Equal("Alpha", backward.City.CityName);
    }

    [Fact]
    public void FindNearest_SameNameAndDistance_PicksTheSmallerIdRegardlessOfOrder()
    {
        var lowId = City("Twin", 50.25, 30.0, new Guid("00000000-0000-0000-0000-000000000001"));
        var highId = City("Twin", 49.75, 30.0, new Guid("00000000-0000-0000-0000-000000000002"));

        var forward = NearestCityFinder.FindNearest([highId, lowId], 50.0, 30.0, 100);
        var backward = NearestCityFinder.FindNearest([lowId, highId], 50.0, 30.0, 100);

        Assert.NotNull(forward);
        Assert.NotNull(backward);
        Assert.Equal(lowId.CityId, forward.City.CityId);
        Assert.Equal(lowId.CityId, backward.City.CityId);
    }
}
