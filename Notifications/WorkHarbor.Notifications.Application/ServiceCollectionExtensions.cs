using Microsoft.Extensions.DependencyInjection;
using WorkHarbor.Notifications.Application.Preferences;

namespace WorkHarbor.Notifications.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNotificationsApplication(this IServiceCollection services)
    {
        services.AddScoped<NotificationPreferenceService>();

        return services;
    }
}
