using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.Identity.Api;

public static class ServiceCollectionExtensions
{
    // Owns the JWT bearer scheme and the rate-limiter policies; CORS, the auth fallback policy and middleware order stay in the host.
    // AddSharedApiConventions() (host-level, SharedKernel.AspNetCore) installs the validation filter process-wide.
    public static IServiceCollection AddIdentityApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers().AddApplicationPart(typeof(ServiceCollectionExtensions).Assembly);

        services.AddValidatorsFromAssemblyContaining<IdentityExceptionHandler>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.ConfigureOptions<ConfigureJwtBearerOptions>();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = RateLimitRejectionHandler.WriteAsync;
        });
        services.ConfigureOptions<ConfigureRateLimitPolicies>();

        services.AddProblemDetails();
        services.AddExceptionHandler<IdentityExceptionHandler>();

        return services;
    }
}
