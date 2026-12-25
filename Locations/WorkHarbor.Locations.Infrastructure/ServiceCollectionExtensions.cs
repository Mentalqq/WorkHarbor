using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using WorkHarbor.SharedKernel.Persistence;
using Microsoft.Extensions.Options;
using WorkHarbor.Locations.Application;
using WorkHarbor.Locations.Application.Countries;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Application.Resolve;
using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Application.Suggestions;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Locations.Infrastructure.Geocoding;
using WorkHarbor.Locations.Infrastructure.Import;
using WorkHarbor.Locations.Infrastructure.Persistence;
using WorkHarbor.Locations.Infrastructure.Persistence.Repositories;
using WorkHarbor.Locations.Infrastructure.Startup;

namespace WorkHarbor.Locations.Infrastructure;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Locations";

    private static readonly TimeSpan GeocoderTimeout = TimeSpan.FromSeconds(10);

    public static IServiceCollection AddLocationsInfrastructure(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddDbContext<LocationsModuleDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"Missing connection string '{ConnectionStringName}'.");

            options.UseModuleNpgsql<LocationsModuleDbContext>(connectionString, LocationsModuleDbContext.Schema);
        });
        services.AddHealthChecks().AddDbContextCheck<LocationsModuleDbContext>();

        services.AddScoped<IRegionRepository, RegionRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<ICityCandidateRepository, CityCandidateRepository>();
        services.AddScoped<ICitySuggestionRepository, CitySuggestionRepository>();
        services.AddScoped<ILocationsUnitOfWork, LocationsUnitOfWork>();
        services.AddScoped<ILocationLookup, LocationLookupService>();

        services.AddOptions<GeoNamesImportOptions>()
            .Bind(configuration.GetSection(GeoNamesImportOptions.SectionName))
            .Validate(o => o.MinPopulation >= 0, "Locations:Import:MinPopulation must not be negative.")
            .ValidateOnStart();
        services.AddHttpClient<GeoNamesImportService>(client => client.Timeout = TimeSpan.FromMinutes(10));

        services.AddOptions<GeocodingOptions>()
            .Bind(configuration.GetSection(GeocodingOptions.SectionName))
            .Validate(o => Uri.TryCreate(o.BaseUrl, UriKind.Absolute, out _), "Locations:Geocoding:BaseUrl must be an absolute URL.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.UserAgent), "Locations:Geocoding:UserAgent is required.")
            .Validate(o => o.MinIntervalMs >= 0, "Locations:Geocoding:MinIntervalMs must not be negative.")
            .Validate(o => o.MaxQueueLength > 0, "Locations:Geocoding:MaxQueueLength must be positive.")
            .ValidateOnStart();
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<GeocodingThrottle>();
        services.AddHttpClient<IGeocoder, NominatimGeocoder>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<GeocodingOptions>>().Value;

            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.DefaultRequestHeaders.UserAgent.ParseAdd(options.UserAgent);
            client.Timeout = GeocoderTimeout;
        });

        // Hosted services start in registration order: migration first, then the seed that depends on the schema existing.
        // Each guards itself with environment.IsDevelopment(), same as Identity's.
        services.AddHostedService<DatabaseMigrationHostedService>();
        services.AddHostedService<GeoNamesSeedHostedService>();

        return services;
    }
}
