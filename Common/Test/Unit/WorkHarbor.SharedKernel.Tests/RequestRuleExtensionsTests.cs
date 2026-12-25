using FluentValidation;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.SharedKernel.Tests;

public class RequestRuleExtensionsTests
{
    [Theory]
    [InlineData("UA", true)]
    [InlineData("ua", true)]
    [InlineData("U", false)]
    [InlineData("UKR", false)]
    [InlineData("U1", false)]
    [InlineData("12", false)]
    [InlineData("UA\n", false)]
    [InlineData(null, true)] // NotEmpty at the call site rejects a missing value.
    public void CountryCodeFormat_AcceptsOnlyTwoLetters(string? value, bool expected)
    {
        var validator = new InlineValidator<Holder>();
        validator.RuleFor(x => x.Text).CountryCodeFormat();

        Assert.Equal(expected, validator.Validate(new Holder(value, null)).IsValid);
    }

    [Theory]
    [InlineData("en", true)]
    [InlineData("ar", true)]
    [InlineData("EN", false)]
    [InlineData("fr", false)]
    [InlineData(null, false)]
    public void SupportedLanguage_AcceptsOnlyTheLowercaseCodes(string? value, bool expected)
    {
        var validator = new InlineValidator<Holder>();
        validator.RuleFor(x => x.Text).SupportedLanguage();

        Assert.Equal(expected, validator.Validate(new Holder(value, null)).IsValid);
    }

    [Theory]
    [InlineData(-90d, true)]
    [InlineData(90d, true)]
    [InlineData(90.0001, false)]
    [InlineData(double.NaN, false)]
    public void ValidLatitude_AcceptsTheClosedRange(double value, bool expected)
    {
        var validator = new InlineValidator<Holder>();
        validator.RuleFor(x => x.Number).ValidLatitude();

        Assert.Equal(expected, validator.Validate(new Holder(null, value)).IsValid);
    }

    [Theory]
    [InlineData(-180d, true)]
    [InlineData(180d, true)]
    [InlineData(-180.0001, false)]
    [InlineData(double.PositiveInfinity, false)]
    public void ValidLongitude_AcceptsTheClosedRange(double value, bool expected)
    {
        var validator = new InlineValidator<Holder>();
        validator.RuleFor(x => x.Number).ValidLongitude();

        Assert.Equal(expected, validator.Validate(new Holder(null, value)).IsValid);
    }

    private sealed record Holder(string? Text, double? Number);
}
