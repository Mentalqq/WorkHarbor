using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Domain.Exceptions;

namespace WorkHarbor.Locations.Domain.Tests;

public class CountryEntityTests
{
    private static CountryEntity Create(
        string? isoCode = "EG",
        string? name = "Egypt",
        string? dialCode = "+20",
        double latitude = 26.8206,
        double longitude = 30.8025,
        double defaultZoom = 5,
        bool isEnabled = true) =>
        CountryEntity.Create(isoCode, name, dialCode, latitude, longitude, defaultZoom, isEnabled);

    [Fact]
    public void Create_ValidInput_UppercasesTheIsoCodeAndTrimsTheNameAndDialCode()
    {
        var country = Create(isoCode: " eg ", name: " Egypt ", dialCode: " +20 ");

        Assert.Equal("EG", country.IsoCode);
        Assert.Equal("Egypt", country.Name);
        Assert.Equal("+20", country.DialCode);
        Assert.True(country.IsEnabled);
    }

    [Fact]
    public void Create_ValidInput_KeepsTheMapCentreAndZoom()
    {
        var country = Create();

        Assert.Equal(26.8206, country.Latitude);
        Assert.Equal(30.8025, country.Longitude);
        Assert.Equal(5, country.DefaultZoom);
    }

    [Theory]
    [InlineData(91, 0, 5)]
    [InlineData(0, -181, 5)]
    [InlineData(0, 0, -1)]
    [InlineData(0, 0, 23)]
    [InlineData(0, 0, double.NaN)]
    public void Create_CentreOrZoomOutOfRange_Throws(double latitude, double longitude, double defaultZoom)
    {
        Assert.Throws<DomainRuleViolationException>(
            () => Create(latitude: latitude, longitude: longitude, defaultZoom: defaultZoom));
    }

    [Fact]
    public void Create_IsEnabledFalse_IsPreserved()
    {
        var country = Create(isEnabled: false);

        Assert.False(country.IsEnabled);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("E")]
    [InlineData("EGY")]
    [InlineData("E1")]
    public void Create_InvalidIsoCode_Throws(string? isoCode)
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(isoCode: isoCode));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankName_Throws(string? name)
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(name: name));
    }

    [Fact]
    public void Create_NameOverLimit_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => Create(name: new string('x', CountryEntity.MaxNameLength + 1)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("20")]
    [InlineData("+")]
    [InlineData("+2O")]
    public void Create_InvalidDialCode_Throws(string? dialCode)
    {
        Assert.Throws<DomainRuleViolationException>(() => Create(dialCode: dialCode));
    }

    [Fact]
    public void Create_DialCodeOverLimit_Throws()
    {
        var tooLong = "+" + new string('1', CountryEntity.MaxDialCodeLength);

        Assert.Throws<DomainRuleViolationException>(() => Create(dialCode: tooLong));
    }
}
