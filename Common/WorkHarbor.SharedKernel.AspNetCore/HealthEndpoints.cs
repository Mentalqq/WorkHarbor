using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class HealthEndpoints
{
    // The default response writer sends the status word only: no check names, no exception text.
    public static WebApplication MapSharedHealthChecks(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
        app.MapHealthChecks("/health").AllowAnonymous();

        return app;
    }
}
