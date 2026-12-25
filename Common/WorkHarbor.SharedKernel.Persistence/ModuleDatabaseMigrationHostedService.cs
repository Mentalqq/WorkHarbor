using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace WorkHarbor.SharedKernel.Persistence;

// Development only; a deployed environment applies migrations out of band (reviewed SQL).
public sealed partial class ModuleDatabaseMigrationHostedService<TContext> : IHostedService
    where TContext : DbContext
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<TContext> _logger;

    public ModuleDatabaseMigrationHostedService(
        IServiceProvider serviceProvider, IHostEnvironment environment, ILogger<TContext> logger)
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
        var db = scope.ServiceProvider.GetRequiredService<TContext>();

        if (db.Database.HasPendingModelChanges())
            throw new InvalidOperationException(
                $"Model changed, run: dotnet ef migrations add <Name> --context {typeof(TContext).Name}");

        var pending = (await db.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
        await db.Database.MigrateAsync(cancellationToken);

        foreach (var migration in pending)
            LogApplied(_logger, migration);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    [LoggerMessage(Level = LogLevel.Information, Message = "Applied migration {Migration}")]
    private static partial void LogApplied(ILogger logger, string migration);
}
