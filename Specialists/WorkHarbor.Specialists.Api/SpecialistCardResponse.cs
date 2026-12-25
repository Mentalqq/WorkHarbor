using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Api;

public sealed record SpecialistCardResponse(
    Guid Id,
    string? FullName,
    Guid? PhotoFileId,
    string? ExternalPhotoUrl,
    string? BioSnippet,
    IReadOnlyList<Guid> TradeIds,
    decimal? FromPrice,
    string CurrencyCode,
    bool IsSaved)
{
    public static SpecialistCardResponse From(SpecialistCard card) =>
        new(
            card.Id,
            card.FullName,
            card.PhotoFileId,
            card.ExternalPhotoUrl,
            card.BioSnippet,
            card.TradeIds,
            card.FromPrice,
            card.CurrencyCode,
            card.IsSaved);
}
