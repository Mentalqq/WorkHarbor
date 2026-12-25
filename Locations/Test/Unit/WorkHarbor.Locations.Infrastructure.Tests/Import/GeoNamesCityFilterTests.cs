using WorkHarbor.Locations.Infrastructure.Import;

namespace WorkHarbor.Locations.Infrastructure.Tests.Import;

public class GeoNamesCityFilterTests
{
    private const long MinPopulation = 20000;

    private static GeoNamesRow Row(string featureCode, long population) =>
        new("Somewhere", "UA", "30", featureCode, "Europe/Kyiv", 49.0, 28.0, population);

    [Theory]
    [InlineData("PPLC")]
    [InlineData("PPLA")]
    public void Keeps_CapitalOrFirstOrderSeat_EvenWithZeroPopulation(string featureCode)
    {
        Assert.True(GeoNamesCityFilter.Keeps(Row(featureCode, 0), MinPopulation));
    }

    [Fact]
    public void Keeps_OrdinaryPlaceAtTheThreshold_IsKept()
    {
        Assert.True(GeoNamesCityFilter.Keeps(Row("PPL", MinPopulation), MinPopulation));
    }

    [Fact]
    public void Keeps_OrdinaryPlaceBelowTheThreshold_IsDropped()
    {
        Assert.False(GeoNamesCityFilter.Keeps(Row("PPL", MinPopulation - 1), MinPopulation));
    }

    [Fact]
    public void Keeps_LowerOrderSeatBelowTheThreshold_IsDropped()
    {
        Assert.False(GeoNamesCityFilter.Keeps(Row("PPLA2", 500), MinPopulation));
    }

    [Fact]
    public void Keeps_ThresholdOfZero_KeepsEverything()
    {
        Assert.True(GeoNamesCityFilter.Keeps(Row("PPL", 0), 0));
    }
}
