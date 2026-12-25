namespace WorkHarbor.Specialists.Application.Search;

public sealed record SpecialistCard(
    Guid Id,
    string? FullName,
    Guid? PhotoFileId,
    string? ExternalPhotoUrl,
    string? BioSnippet,
    IReadOnlyList<Guid> TradeIds,
    decimal? FromPrice,
    string CurrencyCode,
    bool IsSaved);
