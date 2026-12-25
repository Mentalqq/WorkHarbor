using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

public class TradeCatalogSynchronizerTests
{
    private readonly ITradeCatalogRepository _catalog = Substitute.For<ITradeCatalogRepository>();
    private readonly ISpecialistsUnitOfWork _unitOfWork = Substitute.For<ISpecialistsUnitOfWork>();
    private readonly List<TradeEntity> _trades = [];
    private readonly List<CatalogServiceEntity> _services = [];
    private readonly TradeCatalogSynchronizer _sut;

    public TradeCatalogSynchronizerTests()
    {
        _catalog.ListTradesForUpdateAsync(Arg.Any<CancellationToken>()).Returns(_trades);
        _catalog.ListServicesForUpdateAsync(Arg.Any<CancellationToken>()).Returns(_services);
        _catalog.When(c => c.Add(Arg.Any<TradeEntity>())).Do(call => _trades.AddRange(call.Args().OfType<TradeEntity>()));
        _catalog.When(c => c.Add(Arg.Any<CatalogServiceEntity>())).Do(call => _services.AddRange(call.Args().OfType<CatalogServiceEntity>()));
        _sut = new TradeCatalogSynchronizer(_catalog, _unitOfWork);
    }

    private static TradeCatalogSeed Seed(string tradeName = "Plumbing", string serviceName = "Drain cleaning") =>
        new([new TradeSeed("plumbing", tradeName, 1, [new ServiceSeed("plumbing.drain-cleaning", serviceName, 1)])]);

    [Fact]
    public async Task SyncAsync_EmptyCatalog_InsertsTradesAndServicesLinkedToTheirTrade()
    {
        await _sut.SyncAsync(Seed(), CancellationToken.None);

        var trade = Assert.Single(_trades);
        var service = Assert.Single(_services);
        Assert.Equal("plumbing", trade.Key);
        Assert.True(trade.IsEnabled);
        Assert.Equal(trade.Id, service.TradeId);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SyncAsync_ExistingKeys_UpdatesNameAndOrderWithoutInserting()
    {
        var trade = TradeEntity.Create("plumbing", "Old trade", 9, isEnabled: true);
        _trades.Add(trade);
        _services.Add(CatalogServiceEntity.Create(trade.Id, "plumbing.drain-cleaning", "Old service", 9, isEnabled: true));

        await _sut.SyncAsync(Seed("New trade", "New service"), CancellationToken.None);

        Assert.Equal("New trade", trade.Name);
        Assert.Equal(1, trade.SortOrder);
        Assert.Equal("New service", Assert.Single(_services).Name);
        _catalog.DidNotReceive().Add(Arg.Any<TradeEntity>());
        _catalog.DidNotReceive().Add(Arg.Any<CatalogServiceEntity>());
    }

    [Fact]
    public async Task SyncAsync_KeyMissingFromTheSeed_IsKeptAndStaysDisabledIfItWas()
    {
        var retired = TradeEntity.Create("retired", "Retired", 5, isEnabled: false);
        _trades.Add(retired);

        await _sut.SyncAsync(Seed(), CancellationToken.None);

        Assert.Contains(retired, _trades);
        Assert.False(retired.IsEnabled);
        Assert.Equal("Retired", retired.Name);
    }

    [Fact]
    public async Task SyncAsync_RunTwice_InsertsEachKeyOnce()
    {
        await _sut.SyncAsync(Seed(), CancellationToken.None);
        await _sut.SyncAsync(Seed(), CancellationToken.None);

        Assert.Single(_trades);
        Assert.Single(_services);
    }
}
