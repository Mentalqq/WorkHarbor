using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.SharedKernel.Tests;

public class ProblemExceptionHandlerTests
{
    [Fact]
    public async Task SharedHandler_DomainRuleViolation_Writes400()
    {
        var (handled, status, body) = await HandleAsync(
            service => new SharedExceptionHandler(service), new DomainRuleViolationException("Name is required."));

        Assert.True(handled);
        Assert.Equal(400, status);
        AssertProblem(body, 400, "Invalid request.", "Name is required.");
    }

    [Fact]
    public async Task SharedHandler_ConcurrencyConflict_Writes409()
    {
        var exception = new ConcurrencyConflictException(new Exception());

        var (handled, status, body) = await HandleAsync(service => new SharedExceptionHandler(service), exception);

        Assert.True(handled);
        Assert.Equal(409, status);
        AssertProblem(body, 409, "Conflict.", exception.Message);
    }

    [Fact]
    public async Task TryHandleAsync_UnmappedException_ReturnsFalseAndWritesNothing()
    {
        var (handled, status, body) = await HandleAsync(
            service => new SharedExceptionHandler(service), new InvalidOperationException("secret"));

        Assert.False(handled);
        Assert.Equal(200, status);
        Assert.Empty(body);
    }

    [Fact]
    public async Task TryHandleAsync_HandlerThatExtends_AddsTheExtension()
    {
        var (_, status, body) = await HandleAsync(
            service => new ExtendingHandler(service), new InvalidOperationException("Not ready."));

        Assert.Equal(409, status);
        using var json = JsonDocument.Parse(body);
        Assert.Equal("bio", json.RootElement.GetProperty("missingSteps")[0].GetString());
    }

    private static void AssertProblem(string body, int status, string title, string detail)
    {
        using var json = JsonDocument.Parse(body);
        var root = json.RootElement;

        Assert.Equal(status, root.GetProperty("status").GetInt32());
        Assert.Equal(title, root.GetProperty("title").GetString());
        Assert.Equal(detail, root.GetProperty("detail").GetString());
        Assert.Equal($"https://httpstatuses.io/{status}", root.GetProperty("type").GetString());
    }

    private static async Task<(bool Handled, int Status, string Body)> HandleAsync(
        Func<IProblemDetailsService, IExceptionHandler> createHandler, Exception exception)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddProblemDetails();
        await using var provider = services.BuildServiceProvider();

        using var response = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = provider };
        context.Response.Body = response;

        var handler = createHandler(provider.GetRequiredService<IProblemDetailsService>());
        var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        return (handled, context.Response.StatusCode, System.Text.Encoding.UTF8.GetString(response.ToArray()));
    }

    private sealed class ExtendingHandler(IProblemDetailsService problemDetailsService)
        : ProblemExceptionHandler(problemDetailsService)
    {
        protected override (int Status, string Title)? Map(Exception exception) => (409, "Conflict.");

        protected override void Extend(HttpContext httpContext, Exception exception, ProblemDetails problem) =>
            problem.Extensions["missingSteps"] = new[] { "bio" };
    }
}
