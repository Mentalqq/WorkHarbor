using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class ProblemResponse
{
    public static async ValueTask<bool> WriteAsync(
        IProblemDetailsService problemDetailsService,
        HttpContext httpContext,
        int status,
        string title,
        string detail,
        Exception? exception = null,
        Action<ProblemDetails>? extend = null)
    {
        httpContext.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Type = $"https://httpstatuses.io/{status}",
        };
        extend?.Invoke(problem);

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext { HttpContext = httpContext, Exception = exception, ProblemDetails = problem });
    }

    // Whole seconds, rounded up and never zero: a client told "0" would retry at once and be refused again.
    public static void SetRetryAfter(HttpContext httpContext, TimeSpan retryAfter) =>
        httpContext.Response.Headers.RetryAfter =
            Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
}
