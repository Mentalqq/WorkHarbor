using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Trades;

public sealed class SpecialistTradeService
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly ISpecialistTradeRepository _trades;
    private readonly ISpecialistServiceRepository _services;
    private readonly ITradeCatalogRepository _catalog;
    private readonly ISpecialistsUnitOfWork _unitOfWork;
    private readonly SpecialistProfileReader _reader;

    public SpecialistTradeService(
        ISpecialistProfileRepository profiles,
        ISpecialistTradeRepository trades,
        ISpecialistServiceRepository services,
        ITradeCatalogRepository catalog,
        ISpecialistsUnitOfWork unitOfWork,
        SpecialistProfileReader reader)
    {
        _profiles = profiles;
        _trades = trades;
        _services = services;
        _catalog = catalog;
        _unitOfWork = unitOfWork;
        _reader = reader;
    }

    public async Task<SpecialistProfile> SetTradesAsync(
        Guid userId, IReadOnlyCollection<Guid> tradeIds, CancellationToken cancellationToken)
    {
        var wanted = tradeIds.ToHashSet();
        if (wanted.Count != tradeIds.Count)
            throw new InvalidTradeSelectionException("Trades must not repeat.");
        if (wanted.Count is < 1 or > SpecialistTradeEntity.MaxPerProfile)
            throw new InvalidTradeSelectionException($"Pick 1-{SpecialistTradeEntity.MaxPerProfile} trades.");

        var profile = await _profiles.FindByUserIdForGuardedChangeAsync(userId, cancellationToken)
            ?? throw new SpecialistProfileNotFoundException();

        var enabled = (await _catalog.ListTradesAsync(cancellationToken))
            .Where(trade => trade.IsEnabled)
            .Select(trade => trade.Id)
            .ToHashSet();
        if (!wanted.All(enabled.Contains))
            throw new InvalidTradeSelectionException("Unknown or unavailable trade.");

        var current = await _trades.ListForUpdateAsync(profile.Id, cancellationToken);
        var removed = current.Where(selection => !wanted.Contains(selection.TradeId)).ToList();

        var services = await _services.ListByProfileAsync(profile.Id, cancellationToken);
        if (services.Any(service => removed.Any(selection => selection.TradeId == service.TradeId)))
            throw new TradeHasServicesException();

        foreach (var selection in removed)
            _trades.Remove(selection);

        var kept = current.Select(selection => selection.TradeId).ToHashSet();
        foreach (var tradeId in wanted.Where(id => !kept.Contains(id)))
            _trades.Add(SpecialistTradeEntity.Create(profile.Id, tradeId));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.GetAsync(userId, cancellationToken);
    }
}
