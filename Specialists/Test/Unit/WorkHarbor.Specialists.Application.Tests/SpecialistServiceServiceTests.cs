using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Application.Tests;

public class SpecialistServiceServiceTests
{
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly ISpecialistTradeRepository _trades = Substitute.For<ISpecialistTradeRepository>();
    private readonly ISpecialistServiceRepository _services = Substitute.For<ISpecialistServiceRepository>();
    private readonly ITradeCatalogRepository _catalog = Substitute.For<ITradeCatalogRepository>();
    private readonly ISpecialistsUnitOfWork _unitOfWork = Substitute.For<ISpecialistsUnitOfWork>();
    private readonly SpecialistServiceService _sut;
    private readonly SpecialistProfileEntity _profile;
    private readonly Guid _tradeId = Guid.CreateVersion7();
    private readonly CatalogServiceEntity _catalogService;

    public SpecialistServiceServiceTests()
    {
        _profile = SpecialistProfileEntity.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Europe/Kyiv");
        _catalogService = CatalogServiceEntity.Create(_tradeId, "plumbing.drain-cleaning", "Drain cleaning", 1, isEnabled: true);
        _profiles.FindByUserIdAsync(_profile.UserId, Arg.Any<CancellationToken>()).Returns(_profile);
        _profiles.FindByUserIdForGuardedChangeAsync(_profile.UserId, Arg.Any<CancellationToken>()).Returns(_profile);
        _catalog.FindServiceAsync(_catalogService.Id, Arg.Any<CancellationToken>()).Returns(_catalogService);
        _trades.ListTradeIdsAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([_tradeId]);
        _services.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([]);

        var profileService = ProfileServiceTestFactory.CreateReader(_profiles, _trades, _services, _unitOfWork, _profile);
        _sut = new SpecialistServiceService(_profiles, _trades, _services, _catalog, _unitOfWork, profileService);
    }

    private List<ProfileServiceItem> GivenServices(int count)
    {
        var items = Enumerable.Range(0, count)
            .Select(_ => new ProfileServiceItem(Guid.CreateVersion7(), Guid.CreateVersion7(), _tradeId, 100m))
            .ToList();
        _services.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns(items);
        return items;
    }

    [Fact]
    public async Task AddAsync_SelectedTrade_LoadsTheProfileForAGuardedChange()
    {
        await _sut.AddAsync(_profile.UserId, _catalogService.Id, 100m, CancellationToken.None);

        await _profiles.Received(1).FindByUserIdForGuardedChangeAsync(_profile.UserId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_SelectedTrade_StoresTheServiceWithTheRoundedPrice()
    {
        SpecialistServiceEntity? added = null;
        _services.When(s => s.Add(Arg.Any<SpecialistServiceEntity>())).Do(call => added = call.Arg<SpecialistServiceEntity>());

        await _sut.AddAsync(_profile.UserId, _catalogService.Id, 150.456m, CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(_catalogService.Id, added.CatalogServiceId);
        Assert.Equal(150.46m, added.Price);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_TradeNotSelected_ThrowsConflictWithoutSaving()
    {
        _trades.ListTradeIdsAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([]);

        await Assert.ThrowsAsync<TradeNotSelectedException>(
            () => _sut.AddAsync(_profile.UserId, _catalogService.Id, 100m, CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_SameCatalogServiceTwice_ThrowsConflict()
    {
        _services.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>())
            .Returns([new ProfileServiceItem(Guid.CreateVersion7(), _catalogService.Id, _tradeId, 100m)]);

        await Assert.ThrowsAsync<ServiceAlreadyAddedException>(
            () => _sut.AddAsync(_profile.UserId, _catalogService.Id, 100m, CancellationToken.None));
    }

    [Fact]
    public async Task AddAsync_ThirtyFirstService_ThrowsConflict()
    {
        GivenServices(SpecialistServiceEntity.MaxPerProfile);

        await Assert.ThrowsAsync<ServiceLimitReachedException>(
            () => _sut.AddAsync(_profile.UserId, _catalogService.Id, 100m, CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_UnknownCatalogService_Throws()
    {
        await Assert.ThrowsAsync<CatalogServiceNotFoundException>(
            () => _sut.AddAsync(_profile.UserId, Guid.CreateVersion7(), 100m, CancellationToken.None));
    }

    [Fact]
    public async Task AddAsync_DisabledCatalogService_Throws()
    {
        var disabled = CatalogServiceEntity.Create(_tradeId, "plumbing.old", "Old", 2, isEnabled: false);
        _catalog.FindServiceAsync(disabled.Id, Arg.Any<CancellationToken>()).Returns(disabled);

        await Assert.ThrowsAsync<CatalogServiceNotFoundException>(
            () => _sut.AddAsync(_profile.UserId, disabled.Id, 100m, CancellationToken.None));
    }

    [Fact]
    public async Task AddAsync_InvalidPrice_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(
            () => _sut.AddAsync(_profile.UserId, _catalogService.Id, 0m, CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdatePriceAsync_OwnService_ChangesThePriceAndSaves()
    {
        var service = SpecialistServiceEntity.Create(_profile.Id, _catalogService.Id, 100m);
        _services.FindForUpdateAsync(_profile.Id, service.Id, Arg.Any<CancellationToken>()).Returns(service);

        await _sut.UpdatePriceAsync(_profile.UserId, service.Id, 250m, CancellationToken.None);

        Assert.Equal(250m, service.Price);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdatePriceAsync_ForeignOrUnknownService_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistServiceNotFoundException>(
            () => _sut.UpdatePriceAsync(_profile.UserId, Guid.CreateVersion7(), 250m, CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveAsync_OwnService_RemovesItAndSaves()
    {
        var service = SpecialistServiceEntity.Create(_profile.Id, _catalogService.Id, 100m);
        _services.FindForUpdateAsync(_profile.Id, service.Id, Arg.Any<CancellationToken>()).Returns(service);

        await _sut.RemoveAsync(_profile.UserId, service.Id, CancellationToken.None);

        _services.Received(1).Remove(service);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveAsync_ForeignOrUnknownService_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistServiceNotFoundException>(
            () => _sut.RemoveAsync(_profile.UserId, Guid.CreateVersion7(), CancellationToken.None));
    }
}
