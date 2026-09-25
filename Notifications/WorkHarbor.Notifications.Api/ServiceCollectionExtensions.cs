using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.Notifications.Api;

public static class ServiceCollectionExtensions
{
    // The validation filter itself is installed once, host-wide, by SharedKernel.AspNetCore's AddSharedApiConventions().
    public static IServiceCollection AddNotificationsApi(this IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(ServiceCollectionExtensions).Assembly);
        services.AddValidatorsFromAssemblyContaining<SetPreferencesRequestValidator>();

        services.AddProblemDetails();
        services.AddExceptionHandler<NotificationsExceptionHandler>();

        return services;
    }
}
