using Microsoft.Extensions.DependencyInjection;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Lookup;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Saved;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Contracts;

namespace WorkHarbor.Specialists.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSpecialistsApplication(this IServiceCollection services)
    {
        services.AddScoped<ProfileContentsLoader>();
        services.AddScoped<ISpecialistLookup, SpecialistLookupService>();
        services.AddScoped<SpecialistProfileReader>();
        services.AddScoped<SpecialistProfileService>();
        services.AddScoped<SpecialistPhotoService>();
        services.AddScoped<SpecialistTradeService>();
        services.AddScoped<SpecialistServiceService>();
        services.AddScoped<AvailabilityService>();
        services.AddScoped<PaymentMethodService>();
        services.AddScoped<TradeCatalogService>();
        services.AddScoped<TradeCatalogSynchronizer>();
        services.AddScoped<SpecialistCardBuilder>();
        services.AddScoped<SpecialistSearchService>();
        services.AddScoped<PublicProfileService>();
        services.AddScoped<SavedSpecialistService>();

        return services;
    }
}
