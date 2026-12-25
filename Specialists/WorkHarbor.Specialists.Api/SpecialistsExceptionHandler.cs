using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Specialists.Api;

public sealed class SpecialistsExceptionHandler : ProblemExceptionHandler
{
    public SpecialistsExceptionHandler(IProblemDetailsService problemDetailsService)
        : base(problemDetailsService)
    {
    }

    protected override void Extend(HttpContext httpContext, Exception exception, ProblemDetails problem)
    {
        if (exception is ProfileIncompleteException incomplete)
            problem.Extensions["missingSteps"] = incomplete.MissingSteps;
    }

    protected override (int Status, string Title)? Map(Exception exception) => exception switch
    {
        CityNotFoundException or CatalogServiceNotFoundException
            or InvalidTradeSelectionException or InvalidPaymentMethodsException => (StatusCodes.Status400BadRequest, "Invalid request."),
        SpecialistAccountRequiredException => (StatusCodes.Status403Forbidden, "Specialist account required."),
        SpecialistProfileNotFoundException => (StatusCodes.Status404NotFound, "Specialist profile not found."),
        SpecialistPhotoNotFoundException => (StatusCodes.Status404NotFound, "Photo not found."),
        SpecialistServiceNotFoundException => (StatusCodes.Status404NotFound, "Service not found."),
        ProfileAlreadyExistsException or PhotoAlreadyAttachedException or PhotoLimitReachedException
            or TradeNotSelectedException or ServiceAlreadyAddedException or ServiceLimitReachedException
            or TradeHasServicesException or ProfileIncompleteException => (StatusCodes.Status409Conflict, "Conflict."),
        _ => null,
    };
}
