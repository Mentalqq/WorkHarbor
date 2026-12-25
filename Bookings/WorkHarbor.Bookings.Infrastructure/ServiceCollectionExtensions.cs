using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.Bookings.Application;
using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Infrastructure.Persistence;
using WorkHarbor.Bookings.Infrastructure.Persistence.Repositories;
using WorkHarbor.Bookings.Infrastructure.Sweep;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Bookings.Infrastructure;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Bookings";

    // The environment parameter mirrors the other modules' signature; the migration service reads it from the host itself.
    public static IServiceCollection AddBookingsInfrastructure(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddModuleDbContext<BookingsModuleDbContext>(
            configuration, ConnectionStringName, BookingsModuleDbContext.Schema);

        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IBookingsUnitOfWork, BookingsUnitOfWork>();

        services.AddHostedService<ModuleDatabaseMigrationHostedService<BookingsModuleDbContext>>();
        services.AddHostedService<LapsedBookingSweepHostedService>();

        return services;
    }
}
