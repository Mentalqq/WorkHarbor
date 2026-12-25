using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.Messages.Api;

public static class ServiceCollectionExtensions
{
    // The validation filter itself is installed once, host-wide, by SharedKernel.AspNetCore's AddSharedApiConventions().
    public static IServiceCollection AddMessagesApi(this IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(ServiceCollectionExtensions).Assembly);
        services.AddValidatorsFromAssemblyContaining<SendMessageRequestValidator>();

        services.AddSingleton<SendRateLimiter>();
        services.AddScoped<SendRateLimitFilter>();

        services.AddProblemDetails();
        services.AddExceptionHandler<MessagesExceptionHandler>();

        return services;
    }
}
