using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Files.Application;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Domain.Exceptions;

namespace WorkHarbor.Files.Api;

public sealed class FilesExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public FilesExceptionHandler(IProblemDetailsService problemDetailsService)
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
        DomainRuleViolationException or InvalidImageException => (StatusCodes.Status400BadRequest, "Invalid request."),
        FileTooLargeException or ImageDimensionsTooLargeException
            or BadHttpRequestException { StatusCode: StatusCodes.Status413PayloadTooLarge }
            => (StatusCodes.Status413PayloadTooLarge, "File too large."),
        PhotoNotFoundException => (StatusCodes.Status404NotFound, "Photo not found."),
        PhotoInUseException or ConcurrencyConflictException => (StatusCodes.Status409Conflict, "Conflict."),
        _ => null,
    };
}
