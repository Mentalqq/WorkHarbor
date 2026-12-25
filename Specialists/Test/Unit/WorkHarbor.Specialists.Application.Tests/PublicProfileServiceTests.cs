using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Saved;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

public class PublicProfileServiceTests
{
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly ISpecialistPhotoRepository _photos = Substitute.For<ISpecialistPhotoRepository>();
    private readonly ISpecialistTradeRepository _trades = Substitute.For<ISpecialistTradeRepository>();
    private readonly ISpecialistServiceRepository _services = Substitute.For<ISpecialistServiceRepository>();
    private readonly ITradeCatalogRepository _catalog = Substitute.For<ITradeCatalogRepository>();
    private readonly ISavedSpecialistRepository _saved = Substitute.For<ISavedSpecialistRepository>();
    private readonly IAccountLookup _accounts = Substitute.For<IAccountLookup>();
    private readonly ILocationLookup _locations = Substitute.For<ILocationLookup>();
    private readonly PublicProfileService _sut;

    public PublicProfileServiceTests()
    {
        _photos.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        _trades.ListTradeIdsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        _services.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        _catalog.ListTradesAsync(Arg.Any<CancellationToken>()).Returns([]);
        _catalog.ListServicesAsync(Arg.Any<CancellationToken>()).Returns([]);
        _accounts.FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<Guid, AccountCard>());
        var loader = new ProfileContentsLoader(
            _photos, _trades, _services, ProfileServiceTestFactory.EmptyWindows(), ProfileServiceTestFactory.EmptyMethods());
        _sut = new PublicProfileService(_profiles, loader, _catalog, _saved, _accounts, _locations);
    }

    [Fact]
    public async Task GetAsync_UnknownProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.GetAsync(Guid.CreateVersion7(), Guid.CreateVersion7(), CancellationToken.None));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public async Task GetAsync_DraftOrHiddenProfileOfSomeoneElse_ThrowsNotFound(bool isLive, bool isHidden)
    {
        var profile = Arrange(isLive, isHidden);

        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.GetAsync(Guid.CreateVersion7(), profile.Id, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_OwnDraft_IsReturned()
    {
        var profile = Arrange(isLive: false, isHidden: true);

        var result = await _sut.GetAsync(profile.UserId, profile.Id, CancellationToken.None);

        Assert.Equal(profile.Id, result.Id);
        Assert.Null(result.FromPrice);
    }

    [Fact]
    public async Task GetAsync_DisabledCatalogEntries_AreLeftOutOfServicesAndPrice()
    {
        var profile = Arrange(isLive: true, isHidden: false);
        var trade = TradeEntity.Create("plumbing", "Plumbing", 1, isEnabled: true);
        var disabledTrade = TradeEntity.Create("painting", "Painting", 2, isEnabled: false);
        var enabled = CatalogServiceEntity.Create(trade.Id, "pipe-repair", "Pipe repair", 1, isEnabled: true);
        var disabled = CatalogServiceEntity.Create(trade.Id, "tap", "Tap", 2, isEnabled: false);
        var underDisabledTrade = CatalogServiceEntity.Create(disabledTrade.Id, "wall", "Wall", 1, isEnabled: true);
        _catalog.ListTradesAsync(Arg.Any<CancellationToken>()).Returns([trade, disabledTrade]);
        _catalog.ListServicesAsync(Arg.Any<CancellationToken>()).Returns([enabled, disabled, underDisabledTrade]);
        _trades.ListTradeIdsAsync(profile.Id, Arg.Any<CancellationToken>()).Returns([disabledTrade.Id, trade.Id]);
        _services.ListByProfileAsync(profile.Id, Arg.Any<CancellationToken>()).Returns(
        [
            new ProfileServiceItem(Guid.CreateVersion7(), enabled.Id, trade.Id, 300m),
            new ProfileServiceItem(Guid.CreateVersion7(), disabled.Id, trade.Id, 10m),
            new ProfileServiceItem(Guid.CreateVersion7(), underDisabledTrade.Id, disabledTrade.Id, 20m),
        ]);

        var result = await _sut.GetAsync(Guid.CreateVersion7(), profile.Id, CancellationToken.None);

        Assert.Equal("pipe-repair", Assert.Single(result.Services).Key);
        Assert.Equal(300m, result.FromPrice);
        Assert.Equal([trade.Id], result.TradeIds);
    }

    private SpecialistProfileEntity Arrange(bool isLive, bool isHidden)
    {
        var profile = SpecialistProfileEntity.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Europe/Kyiv");
        if (isLive)
            profile.Publish(DateTime.UnixEpoch);
        profile.SetHidden(isHidden);
        _profiles.FindByIdAsync(profile.Id, Arg.Any<CancellationToken>()).Returns(profile);
        _locations.FindCityAsync(profile.CityId, Arg.Any<CancellationToken>())
            .Returns(SearchTestData.City(profile.CityId, "Europe/Kyiv", "UAH"));
        return profile;
    }
}
