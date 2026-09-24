using Microsoft.AspNetCore.Diagnostics;
using WorkHarbor.Identity.Application;
using WorkHarbor.Identity.Application.Accounts;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Exceptions;

namespace WorkHarbor.Identity.Api;

public sealed class IdentityExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public IdentityExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (Map(exception) is not var (status, title))
            return false;

        if (exception is TooManyRequestsException tooManyRequests)
            ProblemResponse.SetRetryAfter(httpContext, tooManyRequests.RetryAfter);

        return await ProblemResponse.WriteAsync(
            _problemDetailsService, httpContext, status, title, exception.Message, exception);
    }

    private static (int Status, string Title)? Map(Exception exception) => exception switch
    {
        DomainRuleViolationException => (StatusCodes.Status400BadRequest, "Invalid request."),
        InvalidOtpException => (StatusCodes.Status400BadRequest, "Invalid verification code."),
        InvalidExternalTokenException => (StatusCodes.Status401Unauthorized, "Invalid external sign-in."),
        InvalidRefreshTokenException or SessionEndedException => (StatusCodes.Status401Unauthorized, "Invalid session."),
        AccountLimitReachedException => (StatusCodes.Status409Conflict, "Account limit reached."),
        UserNotFoundException => (StatusCodes.Status404NotFound, "User not found."),
        AccountNotFoundException => (StatusCodes.Status404NotFound, "Account not found."),
        DuplicateAuthCredentialException or ConcurrencyConflictException => (StatusCodes.Status409Conflict, "Conflict."),
        TooManyRequestsException => (StatusCodes.Status429TooManyRequests, "Too many requests."),
        _ => null,
    };
}
