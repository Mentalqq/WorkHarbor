using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

public class TradeCatalogServiceTests
{
    private readonly ITradeCatalogRepository _catalog = Substitute.For<ITradeCatalogRepository>();
    private readonly TradeCatalogService _sut;

    public TradeCatalogServiceTests()
    {
        _sut = new TradeCatalogService(_catalog);
    }

    [Fact]
    public async Task ListAsync_UnorderedCatalog_ReturnsTradesAndServicesInSortOrder()
    {
        var second = TradeEntity.Create("electrical", "Electrical", 2, isEnabled: true);
        var first = TradeEntity.Create("plumbing", "Plumbing", 1, isEnabled: true);
        _catalog.ListTradesAsync(Arg.Any<CancellationToken>()).Returns([second, first]);
        _catalog.ListServicesAsync(Arg.Any<CancellationToken>()).Returns(
        [
            CatalogServiceEntity.Create(first.Id, "plumbing.b", "B", 2, isEnabled: true),
            CatalogServiceEntity.Create(first.Id, "plumbing.a", "A", 1, isEnabled: true),
            CatalogServiceEntity.Create(second.Id, "electrical.a", "EA", 1, isEnabled: true),
        ]);

        var trades = await _sut.ListAsync(CancellationToken.None);

        Assert.Equal(["plumbing", "electrical"], trades.Select(t => t.Key));
        Assert.Equal(["plumbing.a", "plumbing.b"], trades[0].Services.Select(s => s.Key));
        Assert.Equal(["electrical.a"], trades[1].Services.Select(s => s.Key));
    }

    [Fact]
    public async Task ListAsync_DisabledTradesAndServices_AreLeftOut()
    {
        var enabled = TradeEntity.Create("plumbing", "Plumbing", 1, isEnabled: true);
        var disabled = TradeEntity.Create("old", "Old", 2, isEnabled: false);
        _catalog.ListTradesAsync(Arg.Any<CancellationToken>()).Returns([enabled, disabled]);
        _catalog.ListServicesAsync(Arg.Any<CancellationToken>()).Returns(
        [
            CatalogServiceEntity.Create(enabled.Id, "plumbing.on", "On", 1, isEnabled: true),
            CatalogServiceEntity.Create(enabled.Id, "plumbing.off", "Off", 2, isEnabled: false),
            CatalogServiceEntity.Create(disabled.Id, "old.on", "OldOn", 1, isEnabled: true),
        ]);

        var trades = await _sut.ListAsync(CancellationToken.None);

        var trade = Assert.Single(trades);
        Assert.Equal("plumbing", trade.Key);
        Assert.Equal(["plumbing.on"], trade.Services.Select(s => s.Key));
    }
}
