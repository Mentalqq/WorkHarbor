using Microsoft.AspNetCore.Http;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Files.Api;

public sealed class FilesExceptionHandler : ProblemExceptionHandler
{
    public FilesExceptionHandler(IProblemDetailsService problemDetailsService)
        : base(problemDetailsService)
    {
    }

    protected override (int Status, string Title)? Map(Exception exception) => exception switch
    {
        InvalidImageException => (StatusCodes.Status400BadRequest, "Invalid request."),
        FileTooLargeException or ImageDimensionsTooLargeException
            or BadHttpRequestException { StatusCode: StatusCodes.Status413PayloadTooLarge }
            => (StatusCodes.Status413PayloadTooLarge, "File too large."),
        PhotoNotFoundException => (StatusCodes.Status404NotFound, "Photo not found."),
        PhotoInUseException => (StatusCodes.Status409Conflict, "Conflict."),
        _ => null,
    };
}
