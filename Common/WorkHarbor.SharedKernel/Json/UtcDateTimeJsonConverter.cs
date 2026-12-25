using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkHarbor.SharedKernel.Json;

// Fixed-width wire format with a "Z", and inbound zone-less values become Utc: Npgsql refuses to write a non-Utc DateTime.
public sealed class UtcDateTimeJsonConverter : JsonConverter<DateTime>
{
    private const string Format = "yyyy-MM-ddTHH:mm:ss.fffffffZ";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Normalise(reader.GetDateTime());

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) =>
        writer.WriteStringValue(Normalise(value).ToString(Format, CultureInfo.InvariantCulture));

    private static DateTime Normalise(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
    };
}
