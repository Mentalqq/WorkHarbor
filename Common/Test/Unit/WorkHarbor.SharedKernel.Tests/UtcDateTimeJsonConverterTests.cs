using System.Globalization;
using System.Text.Json;
using WorkHarbor.SharedKernel.Json;

namespace WorkHarbor.SharedKernel.Tests;

public class UtcDateTimeJsonConverterTests
{
    private static readonly JsonSerializerOptions Options = new() { Converters = { new UtcDateTimeJsonConverter() } };

    private static readonly DateTime Instant = new(2026, 3, 4, 5, 6, 7, 123, DateTimeKind.Utc);

    private const string Wire = "\"2026-03-04T05:06:07.1230000Z\"";

    [Fact]
    public void Write_UnderACultureWithAnotherCalendar_KeepsTheGregorianWireFormat()
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ar-SA");

            var json = JsonSerializer.Serialize(Instant, Options);

            Assert.Equal(Wire, json);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void Write_Utc_IsWrittenUnchanged() => Assert.Equal(Wire, JsonSerializer.Serialize(Instant, Options));

    [Fact]
    public void Write_Local_IsConvertedToUtc() =>
        Assert.Equal(Wire, JsonSerializer.Serialize(Instant.ToLocalTime(), Options));

    [Fact]
    public void Write_ZoneLess_IsTakenAsUtc() =>
        Assert.Equal(Wire, JsonSerializer.Serialize(DateTime.SpecifyKind(Instant, DateTimeKind.Unspecified), Options));

    [Theory]
    [InlineData("\"2026-03-04T05:06:07.123Z\"")]
    [InlineData("\"2026-03-04T07:06:07.123+02:00\"")]
    [InlineData("\"2026-03-04T05:06:07.123\"")]
    public void Read_AnyZoneForm_EndsAsTheSameUtcInstant(string json)
    {
        var value = JsonSerializer.Deserialize<DateTime>(json, Options);

        Assert.Equal(Instant, value);
        Assert.Equal(DateTimeKind.Utc, value.Kind);
    }

    [Fact]
    public void RoundTrip_PreservesEveryTick()
    {
        var precise = Instant.AddTicks(4567);

        var value = JsonSerializer.Deserialize<DateTime>(JsonSerializer.Serialize(precise, Options), Options);

        Assert.Equal(precise, value);
        Assert.Equal(DateTimeKind.Utc, value.Kind);
    }
}
