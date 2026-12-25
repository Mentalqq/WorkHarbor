using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Application.Search;

public sealed record SpecialistSearchFilter(
    Guid CityId,
    Guid? TradeId,
    decimal? MinPrice,
    decimal? MaxPrice,
    PaymentMethod? PaymentMethod,
    bool AvailableNow,
    SpecialistSort Sort);
