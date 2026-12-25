using System.Text;
using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

public class TradeCatalogSeedParserTests
{
    private static MemoryStream Json(string text) => new(Encoding.UTF8.GetBytes(text));

    [Fact]
    public void Parse_TwoTrades_SortOrderFollowsThePositionInTheFile()
    {
        var seed = TradeCatalogSeedParser.Parse(Json("""
            { "trades": [
              { "key": "plumbing", "name": "Plumbing", "services": [
                  { "key": "plumbing.a", "name": "A" }, { "key": "plumbing.b", "name": "B" } ] },
              { "key": "electrical", "name": "Electrical", "services": [] } ] }
            """));

        Assert.Equal([1, 2], seed.Trades.Select(t => t.SortOrder));
        Assert.Equal([1, 2], seed.Trades[0].Services.Select(s => s.SortOrder));
        Assert.Equal("plumbing.b", seed.Trades[0].Services[1].Key);
    }

    [Fact]
    public void Parse_RepeatedServiceKey_Throws()
    {
        var json = """
            { "trades": [ { "key": "t", "name": "T", "services": [
              { "key": "t.a", "name": "A" }, { "key": "t.a", "name": "A again" } ] } ] }
            """;

        Assert.Throws<InvalidOperationException>(() => TradeCatalogSeedParser.Parse(Json(json)));
    }

    [Fact]
    public void Parse_BlankName_Throws()
    {
        var json = """{ "trades": [ { "key": "t", "name": " ", "services": [] } ] }""";

        Assert.Throws<InvalidOperationException>(() => TradeCatalogSeedParser.Parse(Json(json)));
    }

    [Fact]
    public void Parse_ShippedSeedFile_IsValid()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "trades.json");

        using var stream = File.OpenRead(path);
        var seed = TradeCatalogSeedParser.Parse(stream);

        Assert.Equal("plumbing", seed.Trades[0].Key);
        Assert.Equal(7, seed.Trades.Count);
        foreach (var trade in seed.Trades)
        {
            var entity = TradeEntity.Create(trade.Key, trade.Name, trade.SortOrder, isEnabled: true);
            Assert.All(trade.Services, service =>
            {
                Assert.StartsWith(trade.Key + ".", service.Key);
                CatalogServiceEntity.Create(entity.Id, service.Key, service.Name, service.SortOrder, isEnabled: true);
            });
        }
    }
}
