using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

public class SpecialistTradeServiceTests
{
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly ISpecialistTradeRepository _trades = Substitute.For<ISpecialistTradeRepository>();
    private readonly ISpecialistServiceRepository _services = Substitute.For<ISpecialistServiceRepository>();
    private readonly ITradeCatalogRepository _catalog = Substitute.For<ITradeCatalogRepository>();
    private readonly ISpecialistsUnitOfWork _unitOfWork = Substitute.For<ISpecialistsUnitOfWork>();
    private readonly List<SpecialistTradeEntity> _selections = [];
    private readonly SpecialistTradeService _sut;
    private readonly SpecialistProfileEntity _profile;
    private readonly TradeEntity _plumbing = TradeEntity.Create("plumbing", "Plumbing", 1, isEnabled: true);
    private readonly TradeEntity _electrical = TradeEntity.Create("electrical", "Electrical", 2, isEnabled: true);
    private readonly TradeEntity _hidden = TradeEntity.Create("hidden", "Hidden", 3, isEnabled: false);

    public SpecialistTradeServiceTests()
    {
        _profile = SpecialistProfileEntity.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Europe/Kyiv");
        _profiles.FindByUserIdAsync(_profile.UserId, Arg.Any<CancellationToken>()).Returns(_profile);
        _profiles.FindByUserIdForGuardedChangeAsync(_profile.UserId, Arg.Any<CancellationToken>()).Returns(_profile);
        _catalog.ListTradesAsync(Arg.Any<CancellationToken>()).Returns([_plumbing, _electrical, _hidden]);
        _trades.ListForUpdateAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns(_selections);
        _trades.ListTradeIdsAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([]);
        _services.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([]);

        var profileService = ProfileServiceTestFactory.CreateReader(_profiles, _trades, _services, _unitOfWork, _profile);
        _sut = new SpecialistTradeService(_profiles, _trades, _services, _catalog, _unitOfWork, profileService);
    }

    private SpecialistTradeEntity GivenSelected(TradeEntity trade)
    {
        var selection = SpecialistTradeEntity.Create(_profile.Id, trade.Id);
        _selections.Add(selection);
        return selection;
    }

    [Fact]
    public async Task SetTradesAsync_ValidTrades_LoadsTheProfileForAGuardedChange()
    {
        await _sut.SetTradesAsync(_profile.UserId, [_plumbing.Id], CancellationToken.None);

        await _profiles.Received(1).FindByUserIdForGuardedChangeAsync(_profile.UserId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetTradesAsync_ValidTrades_AddsThemAndSavesOnce()
    {
        var added = new List<SpecialistTradeEntity>();
        _trades.When(t => t.Add(Arg.Any<SpecialistTradeEntity>())).Do(call => added.AddRange(call.Args().OfType<SpecialistTradeEntity>()));

        await _sut.SetTradesAsync(_profile.UserId, [_plumbing.Id, _electrical.Id], CancellationToken.None);

        Assert.Equal(new[] { _plumbing.Id, _electrical.Id }.Order(), added.Select(t => t.TradeId).Order());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetTradesAsync_ReplacingTheSet_RemovesDroppedTradesAndKeepsTheRest()
    {
        var keep = GivenSelected(_plumbing);
        var drop = GivenSelected(_electrical);

        await _sut.SetTradesAsync(_profile.UserId, [_plumbing.Id], CancellationToken.None);

        _trades.Received(1).Remove(drop);
        _trades.DidNotReceive().Remove(keep);
        _trades.DidNotReceive().Add(Arg.Any<SpecialistTradeEntity>());
    }

    [Fact]
    public async Task SetTradesAsync_MoreThanFive_ThrowsWithoutSaving()
    {
        var ids = Enumerable.Range(0, SpecialistTradeEntity.MaxPerProfile + 1).Select(_ => Guid.CreateVersion7()).ToList();

        await Assert.ThrowsAsync<InvalidTradeSelectionException>(
            () => _sut.SetTradesAsync(_profile.UserId, ids, CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetTradesAsync_EmptySelection_Throws()
    {
        await Assert.ThrowsAsync<InvalidTradeSelectionException>(
            () => _sut.SetTradesAsync(_profile.UserId, [], CancellationToken.None));
    }

    [Fact]
    public async Task SetTradesAsync_RepeatedTrade_Throws()
    {
        await Assert.ThrowsAsync<InvalidTradeSelectionException>(
            () => _sut.SetTradesAsync(_profile.UserId, [_plumbing.Id, _plumbing.Id], CancellationToken.None));
    }

    [Fact]
    public async Task SetTradesAsync_UnknownTrade_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<InvalidTradeSelectionException>(
            () => _sut.SetTradesAsync(_profile.UserId, [Guid.CreateVersion7()], CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetTradesAsync_DisabledTrade_Throws()
    {
        await Assert.ThrowsAsync<InvalidTradeSelectionException>(
            () => _sut.SetTradesAsync(_profile.UserId, [_hidden.Id], CancellationToken.None));
    }

    [Fact]
    public async Task SetTradesAsync_RemovingATradeThatStillHasServices_ThrowsConflictWithoutSaving()
    {
        GivenSelected(_plumbing);
        GivenSelected(_electrical);
        _services.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>())
            .Returns([new ProfileServiceItem(Guid.CreateVersion7(), Guid.CreateVersion7(), _electrical.Id, 100m)]);

        await Assert.ThrowsAsync<TradeHasServicesException>(
            () => _sut.SetTradesAsync(_profile.UserId, [_plumbing.Id], CancellationToken.None));

        _trades.DidNotReceive().Remove(Arg.Any<SpecialistTradeEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetTradesAsync_MissingProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.SetTradesAsync(Guid.CreateVersion7(), [_plumbing.Id], CancellationToken.None));
    }
}
