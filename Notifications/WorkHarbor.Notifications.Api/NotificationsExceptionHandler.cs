using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Notifications.Application;
using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.Notifications.Domain.Exceptions;

namespace WorkHarbor.Notifications.Api;

public sealed class NotificationsExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public NotificationsExceptionHandler(IProblemDetailsService problemDetailsService)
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
        DomainRuleViolationException or InvalidPreferencesException => (StatusCodes.Status400BadRequest, "Invalid request."),
        ConcurrencyConflictException => (StatusCodes.Status409Conflict, "Conflict."),
        _ => null,
    };
}
