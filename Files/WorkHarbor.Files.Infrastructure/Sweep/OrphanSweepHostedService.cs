using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkHarbor.Files.Application.Photos;

namespace WorkHarbor.Files.Infrastructure.Sweep;

public sealed class OrphanSweepHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly FilesOptions _options;
    private readonly ILogger<OrphanSweepHostedService> _logger;

    public OrphanSweepHostedService(
        IServiceScopeFactory scopeFactory, FilesOptions options, ILogger<OrphanSweepHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_options.SweepInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
                await SweepOnceAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    // An unhandled exception in a BackgroundService stops the host, so a failed sweep is only logged.
    private async Task SweepOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var sweeper = scope.ServiceProvider.GetRequiredService<OrphanSweeper>();

            var removed = await sweeper.SweepAsync(cancellationToken);
            if (removed > 0)
                _logger.LogInformation("Swept {Count} unattached photos", removed);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Sweeping unattached photos failed; retrying next interval");
        }
    }
}
