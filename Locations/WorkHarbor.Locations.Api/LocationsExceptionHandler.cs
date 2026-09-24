using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Application.Resolve;
using WorkHarbor.Locations.Domain.Exceptions;

namespace WorkHarbor.Locations.Api;

public sealed class LocationsExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public LocationsExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (Map(exception) is not var (status, title))
            return false;

        httpContext.Response.StatusCode = status;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception.Message,
                Type = $"https://httpstatuses.io/{status}",
            },
        });
    }

    private static (int Status, string Title)? Map(Exception exception) => exception switch
    {
        DomainRuleViolationException => (StatusCodes.Status400BadRequest, "Invalid request."),
        AddressNotFoundException => (StatusCodes.Status404NotFound, "Address not found."),
        GeocoderUnavailableException => (StatusCodes.Status503ServiceUnavailable, "Address lookup unavailable."),
        _ => null,
    };
}
