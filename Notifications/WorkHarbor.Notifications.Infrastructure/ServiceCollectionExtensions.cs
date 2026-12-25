using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Notifications.Application;
using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.Notifications.Infrastructure.Persistence;
using WorkHarbor.Notifications.Infrastructure.Persistence.Repositories;

namespace WorkHarbor.Notifications.Infrastructure;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Notifications";

    // The environment parameter mirrors the other modules' signature; the migration service reads it from the host itself.
    public static IServiceCollection AddNotificationsInfrastructure(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddModuleDbContext<NotificationsModuleDbContext>(
            configuration, ConnectionStringName, NotificationsModuleDbContext.Schema);

        services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceRepository>();
        services.AddScoped<INotificationsUnitOfWork, NotificationsUnitOfWork>();

        services.AddHostedService<ModuleDatabaseMigrationHostedService<NotificationsModuleDbContext>>();

        return services;
    }
}
