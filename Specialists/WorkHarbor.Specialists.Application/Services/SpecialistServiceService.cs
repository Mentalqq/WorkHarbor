using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Services;

public sealed class SpecialistServiceService
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly ISpecialistTradeRepository _trades;
    private readonly ISpecialistServiceRepository _services;
    private readonly ITradeCatalogRepository _catalog;
    private readonly ISpecialistsUnitOfWork _unitOfWork;
    private readonly SpecialistProfileReader _reader;

    public SpecialistServiceService(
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

    public async Task<SpecialistProfile> AddAsync(
        Guid userId, Guid catalogServiceId, decimal price, CancellationToken cancellationToken)
    {
        var profile = await _profiles.FindByUserIdForGuardedChangeAsync(userId, cancellationToken)
            ?? throw new SpecialistProfileNotFoundException();

        var catalogService = await _catalog.FindServiceAsync(catalogServiceId, cancellationToken);
        if (catalogService is not { IsEnabled: true })
            throw new CatalogServiceNotFoundException();

        var service = SpecialistServiceEntity.Create(profile.Id, catalogServiceId, price);

        if (!(await _trades.ListTradeIdsAsync(profile.Id, cancellationToken)).Contains(catalogService.TradeId))
            throw new TradeNotSelectedException();

        var existing = await _services.ListByProfileAsync(profile.Id, cancellationToken);
        if (existing.Any(item => item.CatalogServiceId == catalogServiceId))
            throw new ServiceAlreadyAddedException();
        if (existing.Count >= SpecialistServiceEntity.MaxPerProfile)
            throw new ServiceLimitReachedException();

        _services.Add(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.GetAsync(userId, cancellationToken);
    }

    public async Task<SpecialistProfile> UpdatePriceAsync(
        Guid userId, Guid serviceId, decimal price, CancellationToken cancellationToken)
    {
        var service = await FindServiceAsync(userId, serviceId, cancellationToken);

        service.ChangePrice(price);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.GetAsync(userId, cancellationToken);
    }

    public async Task RemoveAsync(Guid userId, Guid serviceId, CancellationToken cancellationToken)
    {
        var service = await FindServiceAsync(userId, serviceId, cancellationToken);

        _services.Remove(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<SpecialistProfileEntity> FindProfileAsync(Guid userId, CancellationToken cancellationToken) =>
        await _profiles.FindByUserIdAsync(userId, cancellationToken) ?? throw new SpecialistProfileNotFoundException();

    private async Task<SpecialistServiceEntity> FindServiceAsync(Guid userId, Guid serviceId, CancellationToken cancellationToken)
    {
        var profile = await FindProfileAsync(userId, cancellationToken);

        return await _services.FindForUpdateAsync(profile.Id, serviceId, cancellationToken)
            ?? throw new SpecialistServiceNotFoundException();
    }
}
