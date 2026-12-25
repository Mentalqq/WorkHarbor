using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Notifications.Application;
using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.Notifications.Infrastructure.Persistence;
using WorkHarbor.Notifications.Infrastructure.Persistence.Repositories;
using WorkHarbor.Notifications.Infrastructure.Startup;

namespace WorkHarbor.Notifications.Infrastructure;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Notifications";

    // The environment parameter mirrors the other modules' signature; the migration service reads it from the host itself.
    public static IServiceCollection AddNotificationsInfrastructure(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddDbContext<NotificationsModuleDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"Missing connection string '{ConnectionStringName}'.");

            options.UseModuleNpgsql<NotificationsModuleDbContext>(connectionString, NotificationsModuleDbContext.Schema);
        });
        services.AddHealthChecks().AddDbContextCheck<NotificationsModuleDbContext>();

        services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceRepository>();
        services.AddScoped<INotificationsUnitOfWork, NotificationsUnitOfWork>();

        services.AddHostedService<DatabaseMigrationHostedService>();

        return services;
    }
}
