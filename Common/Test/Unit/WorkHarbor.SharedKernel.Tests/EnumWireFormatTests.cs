using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.SharedKernel.Tests;

public class EnumWireFormatTests
{
    [Theory]
    [InlineData("monday")]
    [InlineData("Monday")]
    [InlineData("MONDAY")]
    public void TryParse_NameInAnyCase_Parses(string value)
    {
        Assert.True(EnumWireFormat.TryParse<DayOfWeek>(value, out var day));
        Assert.Equal(DayOfWeek.Monday, day);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("9")]
    [InlineData("noday")]
    [InlineData("monday,tuesday")]
    [InlineData(" monday ")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParse_AnythingButASingleName_Fails(string? value) =>
        Assert.False(EnumWireFormat.TryParse<DayOfWeek>(value, out _));

    [Fact]
    public void ToWire_IsTheLowercaseName() => Assert.Equal("monday", EnumWireFormat.ToWire(DayOfWeek.Monday));
}
