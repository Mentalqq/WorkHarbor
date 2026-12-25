using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WorkHarbor.SharedKernel.AspNetCore;

public abstract class ProblemExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    protected ProblemExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (Map(exception) is not var (status, title))
            return false;

        return await ProblemResponse.WriteAsync(
            _problemDetailsService, httpContext, status, title, exception.Message, exception,
            problem => Extend(httpContext, exception, problem));
    }

    protected abstract (int Status, string Title)? Map(Exception exception);

    protected virtual void Extend(HttpContext httpContext, Exception exception, ProblemDetails problem)
    {
    }
}
