using Microsoft.Extensions.DependencyInjection;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Application.FreeTimes;
using WorkHarbor.Bookings.Application.Lookup;
using WorkHarbor.Bookings.Contracts;

namespace WorkHarbor.Bookings.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBookingsApplication(this IServiceCollection services)
    {
        services.AddScoped<FreeTimeService>();
        services.AddScoped<BookingCreationService>();
        services.AddScoped<BookingActionService>();
        services.AddScoped<BookingQueryService>();
        services.AddScoped<BookingViewBuilder>();
        services.AddScoped<IBookingLookup, BookingLookupService>();

        return services;
    }
}
