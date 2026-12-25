using FluentValidation;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.Files.Api;

public static class ServiceCollectionExtensions
{
    // The validation filter itself is installed once, host-wide, by SharedKernel.AspNetCore's AddSharedApiConventions().
    public static IServiceCollection AddFilesApi(this IServiceCollection services)
    {
        services.AddControllers().AddApplicationPart(typeof(ServiceCollectionExtensions).Assembly);
        services.AddValidatorsFromAssemblyContaining<UploadPhotoRequestValidator>();
        services.AddScoped<UploadSizeLimitFilter>();

        // The 429 status and ProblemDetails body come from the host-wide rejection handler set by AddIdentityApi.
        services.AddRateLimiter(options => options.AddConcurrencyLimiter(FileRateLimitPolicies.Upload, limiter =>
        {
            limiter.PermitLimit = FileRateLimitPolicies.MaxConcurrentUploads;
            limiter.QueueLimit = 0;
        }));

        services.AddProblemDetails();
        services.AddExceptionHandler<FilesExceptionHandler>();

        return services;
    }
}
