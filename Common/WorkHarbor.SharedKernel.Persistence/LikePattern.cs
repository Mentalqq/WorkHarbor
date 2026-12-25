namespace WorkHarbor.SharedKernel.Persistence;

public static class LikePattern
{
    // Backslash is Postgres's default LIKE escape character.
    public static string Contains(string text) =>
        "%" + text.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal) + "%";
}
