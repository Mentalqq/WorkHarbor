namespace WorkHarbor.Specialists.Api;

public sealed record SpecialistSearchQueryRequest(
    Guid CityId,
    Guid? TradeId,
    decimal? MinPrice,
    decimal? MaxPrice,
    string? PaymentMethod,
    bool? AvailableNow,
    string? Sort,
    int? Page,
    int? PageSize);
