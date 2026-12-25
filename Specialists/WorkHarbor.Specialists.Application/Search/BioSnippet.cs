namespace WorkHarbor.Specialists.Application.Search;

public static class BioSnippet
{
    public const int MaxLength = 140;

    private const char Ellipsis = '…';

    public static string? From(string? bio)
    {
        if (bio is null || bio.Length <= MaxLength)
            return bio;

        var cut = MaxLength - 1;
        while (cut > 0 && !char.IsWhiteSpace(bio[cut]))
            cut--;

        // One word longer than the limit: cut inside it, but never between the two halves of a surrogate pair.
        if (cut == 0)
            cut = char.IsHighSurrogate(bio[MaxLength - 2]) ? MaxLength - 2 : MaxLength - 1;

        return bio[..cut].TrimEnd() + Ellipsis;
    }
}
