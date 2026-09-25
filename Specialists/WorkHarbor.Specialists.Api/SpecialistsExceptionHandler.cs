using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Specialists.Application;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Api;

public sealed class SpecialistsExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public SpecialistsExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (Map(exception) is not var (status, title))
            return false;

        httpContext.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = exception.Message,
            Type = $"https://httpstatuses.io/{status}",
        };
        if (exception is ProfileIncompleteException incomplete)
            problem.Extensions["missingSteps"] = incomplete.MissingSteps;

        return await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext { HttpContext = httpContext, Exception = exception, ProblemDetails = problem });
    }

    private static (int Status, string Title)? Map(Exception exception) => exception switch
    {
        DomainRuleViolationException or CityNotFoundException or CatalogServiceNotFoundException
            or InvalidTradeSelectionException or InvalidPaymentMethodsException => (StatusCodes.Status400BadRequest, "Invalid request."),
        SpecialistAccountRequiredException => (StatusCodes.Status403Forbidden, "Specialist account required."),
        SpecialistProfileNotFoundException => (StatusCodes.Status404NotFound, "Specialist profile not found."),
        SpecialistPhotoNotFoundException => (StatusCodes.Status404NotFound, "Photo not found."),
        SpecialistServiceNotFoundException => (StatusCodes.Status404NotFound, "Service not found."),
        ProfileAlreadyExistsException or PhotoAlreadyAttachedException or PhotoLimitReachedException
            or TradeNotSelectedException or ServiceAlreadyAddedException or ServiceLimitReachedException
            or TradeHasServicesException or ProfileIncompleteException or ConcurrencyConflictException => (StatusCodes.Status409Conflict, "Conflict."),
        _ => null,
    };
}
