using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.Locations.Api;

public static class ServiceCollectionExtensions
{
    // The validation filter itself is installed once, host-wide, by SharedKernel.AspNetCore's AddSharedApiConventions().
    public static IServiceCollection AddLocationsApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers().AddApplicationPart(typeof(ServiceCollectionExtensions).Assembly);
        services.AddValidatorsFromAssemblyContaining<RegionsQueryValidator>();

        services.AddOptions<GeocodingRateLimitOptions>()
            .Bind(configuration.GetSection(GeocodingRateLimitOptions.SectionName))
            .Validate(o => o.PerIpPerMinute > 0, "Locations:Geocoding:PerIpPerMinute must be positive.")
            .Validate(o => o.MaxConcurrentPerIp > 0, "Locations:Geocoding:MaxConcurrentPerIp must be positive.")
            .ValidateOnStart();
        services.ConfigureOptions<ConfigureLocationsRateLimitPolicies>();

        services.AddProblemDetails();
        services.AddExceptionHandler<LocationsExceptionHandler>();

        return services;
    }
}
