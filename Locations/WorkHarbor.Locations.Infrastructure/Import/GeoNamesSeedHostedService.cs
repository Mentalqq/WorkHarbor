using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkHarbor.Locations.Infrastructure.Persistence;

namespace WorkHarbor.Locations.Infrastructure.Import;

// Development only, like DatabaseMigrationHostedService; a deployed environment seeds reference data out of band.
public sealed partial class GeoNamesSeedHostedService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<GeoNamesSeedHostedService> _logger;

    public GeoNamesSeedHostedService(
        IServiceProvider serviceProvider, IHostEnvironment environment, ILogger<GeoNamesSeedHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _environment = environment;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment())
            return;

        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LocationsModuleDbContext>();

        // Idempotency guard: a re-run must not duplicate the whole catalogue.
        if (await db.Countries.AnyAsync(cancellationToken))
            return;

        var importer = scope.ServiceProvider.GetRequiredService<GeoNamesImportService>();
        LogSeeding(_logger);
        await importer.ImportAsync(cancellationToken);
        LogSeeded(_logger);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    [LoggerMessage(Level = LogLevel.Information, Message = "Seeding Locations reference data from GeoNames...")]
    private static partial void LogSeeding(ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "Locations reference data seeding complete.")]
    private static partial void LogSeeded(ILogger logger);
}
