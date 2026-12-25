namespace WorkHarbor.Specialists.Application.Search;

public sealed record SpecialistCardRow(
    Guid Id,
    Guid UserId,
    Guid CityId,
    string? Bio,
    IReadOnlyList<Guid> TradeIds,
    decimal? FromPrice,
    bool IsSaved);
