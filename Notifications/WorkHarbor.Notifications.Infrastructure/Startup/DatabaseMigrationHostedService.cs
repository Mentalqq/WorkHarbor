using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WorkHarbor.Notifications.Infrastructure.Persistence;

namespace WorkHarbor.Notifications.Infrastructure.Startup;

// Development only; a deployed environment applies migrations out of band (reviewed SQL).
public sealed class DatabaseMigrationHostedService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<DatabaseMigrationHostedService> _logger;

    public DatabaseMigrationHostedService(
        IServiceProvider serviceProvider, IHostEnvironment environment, ILogger<DatabaseMigrationHostedService> logger)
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
        var db = scope.ServiceProvider.GetRequiredService<NotificationsModuleDbContext>();

        if (db.Database.HasPendingModelChanges())
            throw new InvalidOperationException(
                $"Model changed, run: dotnet ef migrations add <Name> --context {nameof(NotificationsModuleDbContext)}");

        var pending = (await db.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
        await db.Database.MigrateAsync(cancellationToken);

        foreach (var migration in pending)
            _logger.LogInformation("Applied migration {Migration}", migration);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
