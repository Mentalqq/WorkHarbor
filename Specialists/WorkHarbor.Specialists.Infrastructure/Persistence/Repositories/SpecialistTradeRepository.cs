using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

public sealed class SpecialistTradeRepository : ISpecialistTradeRepository
{
    private readonly SpecialistsModuleDbContext _db;

    public SpecialistTradeRepository(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Guid>> ListTradeIdsAsync(Guid specialistProfileId, CancellationToken cancellationToken) =>
        await _db.SpecialistTrades.AsNoTracking()
            .Where(t => t.SpecialistProfileId == specialistProfileId)
            .Select(t => t.TradeId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SpecialistTradeEntity>> ListForUpdateAsync(
        Guid specialistProfileId, CancellationToken cancellationToken) =>
        await _db.SpecialistTrades.Where(t => t.SpecialistProfileId == specialistProfileId).ToListAsync(cancellationToken);

    public void Add(SpecialistTradeEntity selection) => _db.SpecialistTrades.Add(selection);

    public void Remove(SpecialistTradeEntity selection) => _db.SpecialistTrades.Remove(selection);
}
