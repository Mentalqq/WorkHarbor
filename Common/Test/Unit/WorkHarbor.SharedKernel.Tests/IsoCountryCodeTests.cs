using WorkHarbor.SharedKernel.Geo;

namespace WorkHarbor.SharedKernel.Tests;

public class IsoCountryCodeTests
{
    // Surrounding whitespace is trimmed here, unlike the request rule, which rejects it.
    [Theory]
    [InlineData("UA")]
    [InlineData("ua")]
    [InlineData(" ua ")]
    [InlineData("UA\n")]
    public void TryNormalize_TwoLetters_ReturnsThemUppercased(string value)
    {
        Assert.True(IsoCountryCode.TryNormalize(value, out var code));
        Assert.Equal("UA", code);
    }

    [Theory]
    [InlineData("U")]
    [InlineData("UKR")]
    [InlineData("U1")]
    [InlineData("12")]
    [InlineData("U\n")]
    [InlineData("")]
    [InlineData(null)]
    public void TryNormalize_AnythingElse_Fails(string? value)
    {
        Assert.False(IsoCountryCode.TryNormalize(value, out var code));
        Assert.Null(code);
    }
}
