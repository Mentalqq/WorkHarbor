using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Catalog;

// Upsert by key: inserts what is missing, refreshes name and order, never deletes or re-enables anything.
public sealed class TradeCatalogSynchronizer
{
    private readonly ITradeCatalogRepository _catalog;
    private readonly ISpecialistsUnitOfWork _unitOfWork;

    public TradeCatalogSynchronizer(ITradeCatalogRepository catalog, ISpecialistsUnitOfWork unitOfWork)
    {
        _catalog = catalog;
        _unitOfWork = unitOfWork;
    }

    public async Task SyncAsync(TradeCatalogSeed seed, CancellationToken cancellationToken)
    {
        var trades = (await _catalog.ListTradesForUpdateAsync(cancellationToken)).ToDictionary(trade => trade.Key);
        var services = (await _catalog.ListServicesForUpdateAsync(cancellationToken)).ToDictionary(service => service.Key);

        foreach (var tradeSeed in seed.Trades)
        {
            if (trades.TryGetValue(tradeSeed.Key, out var trade))
            {
                trade.UpdateDetails(tradeSeed.Name, tradeSeed.SortOrder);
            }
            else
            {
                trade = TradeEntity.Create(tradeSeed.Key, tradeSeed.Name, tradeSeed.SortOrder, isEnabled: true);
                trades[trade.Key] = trade;
                _catalog.Add(trade);
            }

            foreach (var serviceSeed in tradeSeed.Services)
            {
                if (services.TryGetValue(serviceSeed.Key, out var service))
                {
                    service.UpdateDetails(serviceSeed.Name, serviceSeed.SortOrder);
                }
                else
                {
                    service = CatalogServiceEntity.Create(
                        trade.Id, serviceSeed.Key, serviceSeed.Name, serviceSeed.SortOrder, isEnabled: true);
                    services[service.Key] = service;
                    _catalog.Add(service);
                }
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
