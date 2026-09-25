namespace WorkHarbor.Specialists.Application.Catalog;

public sealed class TradeCatalogService
{
    private readonly ITradeCatalogRepository _catalog;

    public TradeCatalogService(ITradeCatalogRepository catalog)
    {
        _catalog = catalog;
    }

    public async Task<IReadOnlyList<CatalogTrade>> ListAsync(CancellationToken cancellationToken)
    {
        var trades = await _catalog.ListTradesAsync(cancellationToken);
        var services = await _catalog.ListServicesAsync(cancellationToken);

        var servicesByTrade = services
            .Where(service => service.IsEnabled)
            .OrderBy(service => service.SortOrder)
            .ToLookup(service => service.TradeId);

        return trades
            .Where(trade => trade.IsEnabled)
            .OrderBy(trade => trade.SortOrder)
            .Select(trade => new CatalogTrade(
                trade.Id,
                trade.Key,
                trade.Name,
                servicesByTrade[trade.Id].Select(service => new CatalogServiceItem(service.Id, service.Key, service.Name)).ToList()))
            .ToList();
    }
}
