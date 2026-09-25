using System.Text.Json;

namespace WorkHarbor.Specialists.Application.Catalog;

// Sort order is the position in the file, so reordering the file reorders the catalog.
public static class TradeCatalogSeedParser
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static TradeCatalogSeed Parse(Stream json)
    {
        var file = JsonSerializer.Deserialize<SeedFile>(json, Options)
            ?? throw new InvalidOperationException("Trade catalog seed is empty.");

        var trades = (file.Trades ?? throw new InvalidOperationException("Trade catalog seed has no 'trades'."))
            .Select((trade, index) => new TradeSeed(
                Required(trade.Key, "trade key"),
                Required(trade.Name, "trade name"),
                index + 1,
                (trade.Services ?? []).Select((service, position) => new ServiceSeed(
                    Required(service.Key, "service key"),
                    Required(service.Name, "service name"),
                    position + 1)).ToList()))
            .ToList();

        EnsureUnique(trades.Select(trade => trade.Key), "trade");
        EnsureUnique(trades.SelectMany(trade => trade.Services).Select(service => service.Key), "service");

        return new TradeCatalogSeed(trades);
    }

    private static string Required(string? value, string what) =>
        string.IsNullOrWhiteSpace(value) ? throw new InvalidOperationException($"Trade catalog seed has a blank {what}.") : value;

    private static void EnsureUnique(IEnumerable<string> keys, string what)
    {
        var duplicate = keys.GroupBy(key => key).FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new InvalidOperationException($"Trade catalog seed repeats the {what} key '{duplicate.Key}'.");
    }

    private sealed record SeedFile(List<SeedTrade>? Trades);

    private sealed record SeedTrade(string? Key, string? Name, List<SeedService>? Services);

    private sealed record SeedService(string? Key, string? Name);
}
