using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.Specialists.Api;

public static class ServiceCollectionExtensions
{
    // The validation filter itself is installed once, host-wide, by SharedKernel.AspNetCore's AddSharedApiConventions().
    public static IServiceCollection AddSpecialistsApi(this IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(ServiceCollectionExtensions).Assembly);
        services.AddValidatorsFromAssemblyContaining<CreateProfileRequestValidator>();

        services.AddProblemDetails();
        services.AddExceptionHandler<SpecialistsExceptionHandler>();

        return services;
    }
}
