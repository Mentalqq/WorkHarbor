using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class ApplicationBuilderExtensions
{
    private const string DocumentPath = "/openapi/v1.json";

    // Call BEFORE UseAuthentication/UseAuthorization or the fallback policy makes /swagger return 401.
    public static WebApplication UseSharedOpenApi(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
            return app;

        // AllowAnonymous: the fallback policy would otherwise 401 the document.
        app.MapOpenApi(DocumentPath).AllowAnonymous();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(DocumentPath, "WorkHarbor API v1");
            options.RoutePrefix = "swagger";
        });

        return app;
    }
}
