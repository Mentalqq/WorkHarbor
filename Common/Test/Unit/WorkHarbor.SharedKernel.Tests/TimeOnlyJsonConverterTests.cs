using System.Text.Json;
using WorkHarbor.SharedKernel.Json;

namespace WorkHarbor.SharedKernel.Tests;

public class TimeOnlyJsonConverterTests
{
    private sealed record Sample(TimeOnly? Start);

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new TimeOnlyJsonConverter() },
    };

    [Theory]
    [InlineData("09:30", 9, 30)]
    [InlineData("00:00", 0, 0)]
    [InlineData("23:59", 23, 59)]
    public void Deserialize_HourMinuteString_BindsTheTime(string text, int hour, int minute)
    {
        var sample = JsonSerializer.Deserialize<Sample>($$"""{ "start": "{{text}}" }""", Options);

        Assert.Equal(new TimeOnly(hour, minute), sample?.Start);
    }

    [Fact]
    public void Deserialize_MissingOrNullTime_BindsNull()
    {
        Assert.Null(JsonSerializer.Deserialize<Sample>("{}", Options)?.Start);
        Assert.Null(JsonSerializer.Deserialize<Sample>("""{ "start": null }""", Options)?.Start);
    }

    [Theory]
    [InlineData("9:30")]
    [InlineData("09:30:00")]
    [InlineData("24:00")]
    [InlineData("09:60")]
    [InlineData("noon")]
    [InlineData("")]
    public void Deserialize_AnyOtherShape_IsRejected(string text)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Sample>($$"""{ "start": "{{text}}" }""", Options));
    }

    [Fact]
    public void Deserialize_NumberInsteadOfString_IsRejected()
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Sample>("""{ "start": 930 }""", Options));
    }

    [Fact]
    public void Serialize_Time_WritesHourMinute()
    {
        var json = JsonSerializer.Serialize(new Sample(new TimeOnly(6, 5)), Options);

        Assert.Equal("""{"start":"06:05"}""", json);
    }
}
