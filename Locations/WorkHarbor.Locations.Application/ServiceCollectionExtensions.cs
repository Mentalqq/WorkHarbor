using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WorkHarbor.Locations.Application.Countries;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Application.Resolve;
using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Application.Suggestions;

namespace WorkHarbor.Locations.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLocationsApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CityResolveOptions>()
            .Bind(configuration.GetSection(CityResolveOptions.SectionName))
            .Validate(o => o.MaxMatchDistanceKm > 0, "Locations:Resolve:MaxMatchDistanceKm must be positive.")
            .ValidateOnStart();
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<CityResolveOptions>>().Value);

        services.AddScoped<RegionSearchService>();
        services.AddScoped<CitySearchService>();
        services.AddScoped<CountryListService>();
        services.AddScoped<ReverseGeocodeService>();
        services.AddScoped<AddressSearchService>();
        services.AddScoped<CitySuggestionService>();

        return services;
    }
}
