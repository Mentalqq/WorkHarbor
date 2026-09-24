using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Domain.Exceptions;

namespace WorkHarbor.Locations.Domain.Tests;

public class CityEntityTests
{
    private static readonly Guid RegionId = Guid.CreateVersion7();

    [Fact]
    public void Create_ValidInput_BelongsToTheRegionWithTrimmedNameZoneAndCoordinates()
    {
        var city = CityEntity.Create(RegionId, "  Lviv  ", " Europe/Kyiv ", 49.84, 24.03);

        Assert.Equal(RegionId, city.RegionId);
        Assert.Equal("Lviv", city.Name);
        Assert.Equal("Europe/Kyiv", city.TimeZone);
        Assert.Equal(49.84, city.Latitude);
        Assert.Equal(24.03, city.Longitude);
    }

    [Fact]
    public void Create_EmptyRegionId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => CityEntity.Create(Guid.Empty, "Lviv", "Europe/Kyiv", 49.84, 24.03));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankName_Throws(string? name)
    {
        Assert.Throws<DomainRuleViolationException>(() => CityEntity.Create(RegionId, name, "Europe/Kyiv", 49.84, 24.03));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankTimeZone_Throws(string? timeZone)
    {
        Assert.Throws<DomainRuleViolationException>(() => CityEntity.Create(RegionId, "Lviv", timeZone, 49.84, 24.03));
    }

    [Fact]
    public void Create_NameOverLimit_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => CityEntity.Create(RegionId, new string('x', CityEntity.MaxNameLength + 1), "Europe/Kyiv", 49.84, 24.03));
    }

    [Theory]
    [InlineData(90.1, 0)]
    [InlineData(-90.1, 0)]
    [InlineData(0, 180.1)]
    [InlineData(0, -180.1)]
    [InlineData(double.NaN, 0)]
    [InlineData(0, double.PositiveInfinity)]
    public void Create_CoordinatesOutOfRange_Throws(double latitude, double longitude)
    {
        Assert.Throws<DomainRuleViolationException>(
            () => CityEntity.Create(RegionId, "Lviv", "Europe/Kyiv", latitude, longitude));
    }

    [Fact]
    public void Create_CoordinatesOnTheLimits_Succeeds()
    {
        var city = CityEntity.Create(RegionId, "Pole", "UTC", -90, 180);

        Assert.Equal(-90, city.Latitude);
        Assert.Equal(180, city.Longitude);
    }
}
