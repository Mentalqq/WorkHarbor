using WorkHarbor.Specialists.Application.Catalog;

namespace WorkHarbor.Specialists.Api;

public sealed record TradeResponse(Guid Id, string Key, string Name, IReadOnlyList<CatalogServiceResponse> Services)
{
    public static TradeResponse From(CatalogTrade trade) =>
        new(trade.Id, trade.Key, trade.Name, trade.Services.Select(CatalogServiceResponse.From).ToList());
}
