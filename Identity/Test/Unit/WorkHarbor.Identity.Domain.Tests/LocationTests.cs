using WorkHarbor.Identity.Domain.Exceptions;
using WorkHarbor.Identity.Domain.ValueObjects;

namespace WorkHarbor.Identity.Domain.Tests;

public class LocationTests
{
    private static Location Create(
        string? countryCode = "UA",
        string? city = "Vinnytsia",
        string? region = "Vinnytsia Oblast",
        string? address = "Vyacheslava Chornovola Street, 29",
        double latitude = 49.2328,
        double longitude = 28.4681,
        string? postalCode = "21050",
        bool isAddressPrivate = true) =>
        Location.Create(countryCode, city, region, address, latitude, longitude, postalCode, isAddressPrivate);

    [Fact]
    public void Create_LowercaseCountryAndPaddedFields_NormalisesThem()
    {
        var location = Create(
            countryCode: " ua ", city: "  Lviv ", region: " Lviv Oblast ", address: " 1 Rynok Sq ", postalCode: " 79000 ");

        Assert.Equal("UA", location.CountryCode);
        Assert.Equal("Lviv", location.City);
        Assert.Equal("Lviv Oblast", location.Region);
        Assert.Equal("1 Rynok Sq", location.Address);
        Assert.Equal("79000", location.PostalCode);
        Assert.True(location.IsAddressPrivate);
    }

    [Fact]
    public void Create_Coordinates_AreStored()
    {
        var location = Create(latitude: -33.5, longitude: 151.25);

        Assert.Equal(-33.5, location.Latitude);
        Assert.Equal(151.25, location.Longitude);
    }

    [Fact]
    public void Create_BlankRegionAndPostalCode_StoreNull()
    {
        var location = Create(region: "  ", postalCode: "");

        Assert.Null(location.Region);
        Assert.Null(location.PostalCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("U")]
    [InlineData("UKR")]
    [InlineData("U1")]
    public void Create_InvalidCountryCode_Throws(string? countryCode)
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(countryCode: countryCode));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Create_BlankCity_Throws(string? city)
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(city: city));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankAddress_Throws(string? address)
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(address: address));
    }

    [Fact]
    public void Create_CityOverLimit_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(city: new string('x', Location.MaxCityLength + 1)));
    }

    [Fact]
    public void Create_RegionAddressAndPostalCodeOverLimit_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(region: new string('x', Location.MaxRegionLength + 1)));
        Assert.Throws<DomainRuleViolationException>(() => Create(address: new string('x', Location.MaxAddressLength + 1)));
        Assert.Throws<DomainRuleViolationException>(() => Create(postalCode: new string('1', Location.MaxPostalCodeLength + 1)));
    }

    [Fact]
    public void Create_FieldsAtTheLimit_Succeed()
    {
        var location = Create(
            address: new string('x', Location.MaxAddressLength), postalCode: new string('1', Location.MaxPostalCodeLength));

        Assert.Equal(Location.MaxAddressLength, location.Address.Length);
    }

    [Theory]
    [InlineData(90.1, 0)]
    [InlineData(-90.1, 0)]
    [InlineData(0, 180.1)]
    [InlineData(0, -180.1)]
    [InlineData(double.NaN, 0)]
    [InlineData(0, double.NegativeInfinity)]
    public void Create_CoordinatesOutOfRange_Throws(double latitude, double longitude)
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(latitude: latitude, longitude: longitude));
    }
}
