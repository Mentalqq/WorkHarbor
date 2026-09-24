namespace WorkHarbor.SharedKernel.Languages;

public static class SupportedLanguages
{
    public const string Default = "en";

    public const int MaxCodeLength = 5;

    public static readonly IReadOnlyList<string> All = ["en", "ar"];

    // Codes are lowercase on the wire and in storage.
    public static bool IsSupported(string? code) => code is not null && All.Contains(code);
}
