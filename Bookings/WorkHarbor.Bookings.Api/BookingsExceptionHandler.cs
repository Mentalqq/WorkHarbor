using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Application.FreeTimes;
using WorkHarbor.Bookings.Domain.Rules;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Bookings.Api;

public sealed class BookingsExceptionHandler : ProblemExceptionHandler
{
    public BookingsExceptionHandler(IProblemDetailsService problemDetailsService)
        : base(problemDetailsService)
    {
    }

    protected override (int Status, string Title)? Map(Exception exception) => exception switch
    {
        PastDateException => (StatusCodes.Status400BadRequest, "Invalid request."),
        BookingActorNotAllowedException => (StatusCodes.Status403Forbidden, "Forbidden."),
        BookingNotFoundException => (StatusCodes.Status404NotFound, "Booking not found."),
        SpecialistNotFoundException => (StatusCodes.Status404NotFound, "Specialist not found."),
        ServiceNotFoundException => (StatusCodes.Status404NotFound, "Service not found."),
        BookingActionNotAllowedException or SpecialistNotBookableException or ClientAddressMissingException
            or TooManyOpenHoldsException or StartTimeUnavailableException or BookingOverlapException
            or AnotherJobInProgressException or BookingStartTooEarlyException => (StatusCodes.Status409Conflict, "Conflict."),
        _ => null,
    };
}
