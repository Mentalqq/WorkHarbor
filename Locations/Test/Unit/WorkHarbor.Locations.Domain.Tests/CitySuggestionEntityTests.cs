using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Domain.Exceptions;

namespace WorkHarbor.Locations.Domain.Tests;

public class CitySuggestionEntityTests
{
    private static readonly Guid UserId = Guid.CreateVersion7();

    [Fact]
    public void Create_ValidInput_NormalisesCountryAndTrimsName()
    {
        var suggestion = CitySuggestionEntity.Create(" ua ", "  Ternopil ", 49.55, 25.59, UserId);

        Assert.Equal("UA", suggestion.CountryCode);
        Assert.Equal("Ternopil", suggestion.Name);
        Assert.Equal(49.55, suggestion.Latitude);
        Assert.Equal(25.59, suggestion.Longitude);
        Assert.Equal(UserId, suggestion.RequestedByUserId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("U")]
    [InlineData("UKR")]
    [InlineData("U1")]
    public void Create_InvalidCountryCode_Throws(string? countryCode)
    {
        Assert.Throws<DomainRuleViolationException>(
            () => CitySuggestionEntity.Create(countryCode, "Ternopil", 49.55, 25.59, UserId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Create_BlankName_Throws(string? name)
    {
        Assert.Throws<DomainRuleViolationException>(() => CitySuggestionEntity.Create("UA", name, 49.55, 25.59, UserId));
    }

    [Fact]
    public void Create_NameOverLimit_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => CitySuggestionEntity.Create(
            "UA", new string('x', CitySuggestionEntity.MaxNameLength + 1), 49.55, 25.59, UserId));
    }

    [Theory]
    [InlineData(91, 0)]
    [InlineData(0, 181)]
    public void Create_CoordinatesOutOfRange_Throws(double latitude, double longitude)
    {
        Assert.Throws<DomainRuleViolationException>(
            () => CitySuggestionEntity.Create("UA", "Ternopil", latitude, longitude, UserId));
    }

    [Fact]
    public void Create_EmptyUserId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => CitySuggestionEntity.Create("UA", "Ternopil", 49.55, 25.59, Guid.Empty));
    }
}
