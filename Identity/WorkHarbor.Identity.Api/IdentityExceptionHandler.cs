using Microsoft.AspNetCore.Mvc;
using WorkHarbor.Identity.Application.Accounts;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Otp;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api;

public sealed class IdentityExceptionHandler : ProblemExceptionHandler
{
    public IdentityExceptionHandler(IProblemDetailsService problemDetailsService)
        : base(problemDetailsService)
    {
    }

    protected override void Extend(HttpContext httpContext, Exception exception, ProblemDetails problem)
    {
        if (exception is TooManyRequestsException tooManyRequests)
            ProblemResponse.SetRetryAfter(httpContext, tooManyRequests.RetryAfter);
    }

    protected override (int Status, string Title)? Map(Exception exception) => exception switch
    {
        InvalidOtpException => (StatusCodes.Status400BadRequest, "Invalid verification code."),
        InvalidExternalTokenException => (StatusCodes.Status401Unauthorized, "Invalid external sign-in."),
        InvalidRefreshTokenException or SessionEndedException => (StatusCodes.Status401Unauthorized, "Invalid session."),
        AccountLimitReachedException => (StatusCodes.Status409Conflict, "Account limit reached."),
        UserNotFoundException => (StatusCodes.Status404NotFound, "User not found."),
        AccountNotFoundException => (StatusCodes.Status404NotFound, "Account not found."),
        DuplicateAuthCredentialException => (StatusCodes.Status409Conflict, "Conflict."),
        TooManyRequestsException => (StatusCodes.Status429TooManyRequests, "Too many requests."),
        _ => null,
    };
}
