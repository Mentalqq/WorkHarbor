using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public static class CatalogValidation
{
    public const int MaxKeyLength = 100;
    public const int MaxNameLength = 100;

    public static string ValidKey(string? key, string label)
    {
        var trimmed = key?.Trim();
        if (string.IsNullOrEmpty(trimmed))
            throw new DomainRuleViolationException($"{label} key is required.");
        if (trimmed.Length > MaxKeyLength)
            throw new DomainRuleViolationException($"{label} key must be at most {MaxKeyLength} characters.");
        if (!trimmed.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c is '-' or '.'))
            throw new DomainRuleViolationException($"{label} key must be lowercase letters, digits, '-' or '.'.");

        return trimmed;
    }

    public static string ValidName(string? name, string label)
    {
        var trimmed = name?.Trim();
        if (string.IsNullOrEmpty(trimmed))
            throw new DomainRuleViolationException($"{label} name is required.");
        if (trimmed.Length > MaxNameLength)
            throw new DomainRuleViolationException($"{label} name must be at most {MaxNameLength} characters.");

        return trimmed;
    }
}
