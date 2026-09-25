using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.Specialists.Application.Catalog;

namespace WorkHarbor.Specialists.Infrastructure.Seed;

// Runs in every environment, after the Development migration service (registration order); a missing schema surfaces as an error.
public sealed class TradeCatalogSeedHostedService : IHostedService
{
    private static readonly string ResourceName = $"{typeof(TradeCatalogSeedHostedService).Namespace}.trades.json";

    private readonly IServiceProvider _serviceProvider;

    public TradeCatalogSeedHostedService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var stream = typeof(TradeCatalogSeedHostedService).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' is missing.");

        var seed = TradeCatalogSeedParser.Parse(stream);

        using var scope = _serviceProvider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<TradeCatalogSynchronizer>().SyncAsync(seed, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
