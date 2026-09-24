using System.Text.RegularExpressions;

namespace WorkHarbor.Identity.Domain.ValueObjects;

public static partial class PhoneNumberFormat
{
    // [0-9] and \z, not \d and $: \d matches non-ASCII digits and $ accepts a trailing newline.
    public const string Pattern = @"^\+[1-9][0-9]{7,14}\z";

    public static bool IsValid(string? phone) => phone is not null && E164().IsMatch(phone);

    [GeneratedRegex(Pattern)]
    private static partial Regex E164();
}
