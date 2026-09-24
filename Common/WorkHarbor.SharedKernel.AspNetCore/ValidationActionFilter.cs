using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace WorkHarbor.SharedKernel.AspNetCore;

// Shared with WorkHarbor.Identity.Api.ValidationActionFilter (pre-existing, module-local copy); this module's
// Api project cannot reference Identity.Api directly, so the second consumer gets this shared copy.
public sealed class ValidationActionFilter : IAsyncActionFilter
{
    private readonly ProblemDetailsFactory _problemDetailsFactory;

    public ValidationActionFilter(ProblemDetailsFactory problemDetailsFactory)
    {
        _problemDetailsFactory = problemDetailsFactory;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var modelState = new ModelStateDictionary();

        foreach (var argument in context.ActionArguments.Values.OfType<object>())
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
                continue;

            var result = await validator.ValidateAsync(
                new ValidationContext<object>(argument), context.HttpContext.RequestAborted);

            foreach (var failure in result.Errors)
                modelState.AddModelError(ToCamelCase(failure.PropertyName), failure.ErrorMessage);
        }

        if (modelState.IsValid)
        {
            await next();
            return;
        }

        context.Result = new BadRequestObjectResult(
            _problemDetailsFactory.CreateValidationProblemDetails(context.HttpContext, modelState));
    }

    private static string ToCamelCase(string name) =>
        name.Length == 0 ? name : char.ToLowerInvariant(name[0]) + name[1..];
}
