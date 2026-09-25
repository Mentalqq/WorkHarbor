using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

public sealed class TradeCatalogRepository : ITradeCatalogRepository
{
    private readonly SpecialistsModuleDbContext _db;

    public TradeCatalogRepository(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TradeEntity>> ListTradesAsync(CancellationToken cancellationToken) =>
        await _db.Trades.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CatalogServiceEntity>> ListServicesAsync(CancellationToken cancellationToken) =>
        await _db.CatalogServices.AsNoTracking().ToListAsync(cancellationToken);

    public Task<CatalogServiceEntity?> FindServiceAsync(Guid catalogServiceId, CancellationToken cancellationToken) =>
        _db.CatalogServices.AsNoTracking().SingleOrDefaultAsync(s => s.Id == catalogServiceId, cancellationToken);

    public async Task<IReadOnlyList<TradeEntity>> ListTradesForUpdateAsync(CancellationToken cancellationToken) =>
        await _db.Trades.ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CatalogServiceEntity>> ListServicesForUpdateAsync(CancellationToken cancellationToken) =>
        await _db.CatalogServices.ToListAsync(cancellationToken);

    public void Add(TradeEntity trade) => _db.Trades.Add(trade);

    public void Add(CatalogServiceEntity service) => _db.CatalogServices.Add(service);
}
