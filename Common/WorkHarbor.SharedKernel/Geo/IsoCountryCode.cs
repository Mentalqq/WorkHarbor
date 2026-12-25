using System.Diagnostics.CodeAnalysis;

namespace WorkHarbor.SharedKernel.Geo;

public static class IsoCountryCode
{
    public static bool TryNormalize(string? value, [NotNullWhen(true)] out string? code)
    {
        var candidate = value?.Trim().ToUpperInvariant();
        code = candidate is { Length: 2 } && candidate.All(char.IsAsciiLetterUpper) ? candidate : null;

        return code is not null;
    }
}
