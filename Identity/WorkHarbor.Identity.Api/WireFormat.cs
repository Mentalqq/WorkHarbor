using WorkHarbor.Identity.Domain.Enums;

namespace WorkHarbor.Identity.Api;

// Enums travel as plain lowercase names. Parsing matches names only: Enum.TryParse alone also accepts "1".
public static class WireFormat
{
    public static string ToWire<TEnum>(TEnum value) where TEnum : struct, Enum =>
        value.ToString().ToLowerInvariant();

    public static bool TryParseRole(string? value, out Role role) => TryParse(value, out role);

    public static bool TryParseExternalProvider(string? value, out AuthProvider provider) =>
        TryParse(value, out provider) && provider != AuthProvider.Phone;

    private static bool TryParse<TEnum>(string? value, out TEnum result) where TEnum : struct, Enum
    {
        result = default;

        return value is not null
            && Enum.GetNames<TEnum>().Any(name => string.Equals(name, value, StringComparison.OrdinalIgnoreCase))
            && Enum.TryParse(value, ignoreCase: true, out result);
    }
}
