using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.SharedKernel.Tests;

public class ValidationActionFilterTests
{
    [Fact]
    public async Task OnActionExecutionAsync_InvalidArgument_Returns400WithCamelCaseFieldsAndSkipsTheAction()
    {
        var (context, actionRan) = await RunAsync(new Body(""));

        var result = Assert.IsType<BadRequestObjectResult>(context.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(result.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("fullName", Assert.Single(problem.Errors).Key);
        Assert.False(actionRan);
    }

    [Fact]
    public async Task OnActionExecutionAsync_ValidArgument_RunsTheAction()
    {
        var (context, actionRan) = await RunAsync(new Body("Ann"));

        Assert.Null(context.Result);
        Assert.True(actionRan);
    }

    private static async Task<(ActionExecutingContext Context, bool ActionRan)> RunAsync(Body body)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddControllers();
        services.AddSingleton<IValidator<Body>, BodyValidator>();
        await using var provider = services.BuildServiceProvider();

        var actionContext = new ActionContext(
            new DefaultHttpContext { RequestServices = provider }, new RouteData(), new ActionDescriptor());
        var context = new ActionExecutingContext(
            actionContext, [], new Dictionary<string, object?> { ["body"] = body }, controller: new object());
        var actionRan = false;
        var filter = new ValidationActionFilter(provider.GetRequiredService<ProblemDetailsFactory>());

        await filter.OnActionExecutionAsync(context, () =>
        {
            actionRan = true;
            return Task.FromResult(new ActionExecutedContext(actionContext, [], controller: new object()));
        });

        return (context, actionRan);
    }

    private sealed record Body(string FullName);

    private sealed class BodyValidator : AbstractValidator<Body>
    {
        public BodyValidator() => RuleFor(x => x.FullName).NotEmpty();
    }
}
