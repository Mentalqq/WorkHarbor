using Microsoft.AspNetCore.Http;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.SharedKernel.AspNetCore;

public sealed class SharedExceptionHandler : ProblemExceptionHandler
{
    public SharedExceptionHandler(IProblemDetailsService problemDetailsService)
        : base(problemDetailsService)
    {
    }

    protected override (int Status, string Title)? Map(Exception exception) => exception switch
    {
        DomainRuleViolationException => (StatusCodes.Status400BadRequest, "Invalid request."),
        ConcurrencyConflictException => (StatusCodes.Status409Conflict, "Conflict."),
        _ => null,
    };
}
