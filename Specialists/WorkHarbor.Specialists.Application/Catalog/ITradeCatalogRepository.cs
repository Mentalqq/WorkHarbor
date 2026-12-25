using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Catalog;

public interface ITradeCatalogRepository
{
    // The catalog is tens of rows: reads return everything and callers filter and order.
    Task<IReadOnlyList<TradeEntity>> ListTradesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<CatalogServiceEntity>> ListServicesAsync(CancellationToken cancellationToken);

    Task<CatalogServiceEntity?> FindServiceAsync(Guid catalogServiceId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TradeEntity>> ListTradesForUpdateAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<CatalogServiceEntity>> ListServicesForUpdateAsync(CancellationToken cancellationToken);

    void Add(TradeEntity trade);

    void Add(CatalogServiceEntity service);
}
