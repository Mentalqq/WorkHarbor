using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.Bookings.Api;

public static class ServiceCollectionExtensions
{
    // The validation filter itself is installed once, host-wide, by SharedKernel.AspNetCore's AddSharedApiConventions().
    public static IServiceCollection AddBookingsApi(this IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(ServiceCollectionExtensions).Assembly);
        services.AddValidatorsFromAssemblyContaining<CreateBookingRequestValidator>();

        services.AddProblemDetails();
        services.AddExceptionHandler<BookingsExceptionHandler>();

        return services;
    }
}
