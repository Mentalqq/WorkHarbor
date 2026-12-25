using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Application;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Saved;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Infrastructure.Seed;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Infrastructure.Persistence;
using WorkHarbor.Specialists.Infrastructure.Persistence.Queries;
using WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

namespace WorkHarbor.Specialists.Infrastructure;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Specialists";

    // The environment parameter mirrors the other modules' signature; the migration service reads it from the host itself.
    public static IServiceCollection AddSpecialistsInfrastructure(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddModuleDbContext<SpecialistsModuleDbContext>(
            configuration, ConnectionStringName, SpecialistsModuleDbContext.Schema);

        services.AddScoped<ISpecialistProfileRepository, SpecialistProfileRepository>();
        services.AddScoped<ISpecialistPhotoRepository, SpecialistPhotoRepository>();
        services.AddScoped<ITradeCatalogRepository, TradeCatalogRepository>();
        services.AddScoped<ISpecialistTradeRepository, SpecialistTradeRepository>();
        services.AddScoped<ISpecialistServiceRepository, SpecialistServiceRepository>();
        services.AddScoped<IAvailabilityRepository, AvailabilityRepository>();
        services.AddScoped<IPaymentMethodRepository, PaymentMethodRepository>();
        services.AddScoped<ISavedSpecialistRepository, SavedSpecialistRepository>();
        services.AddScoped<ISpecialistSearchQuery, SpecialistSearchQuery>();
        services.AddScoped<ISpecialistsUnitOfWork, SpecialistsUnitOfWork>();

        // Hosted services start in registration order: migration first, then the seed that needs the schema.
        services.AddHostedService<ModuleDatabaseMigrationHostedService<SpecialistsModuleDbContext>>();
        services.AddHostedService<TradeCatalogSeedHostedService>();

        return services;
    }
}
