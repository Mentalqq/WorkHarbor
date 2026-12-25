using Microsoft.Extensions.DependencyInjection;

namespace WorkHarbor.SharedKernel.AspNetCore;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSharedOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
            // Without a per-operation requirement the UI shows Authorize but sends no header.
            options.AddOperationTransformer<BearerSecurityRequirementTransformer>();
        });

        return services;
    }

    // MvcOptions is process-wide: registered once here, applies to every module's controllers regardless of which
    // module's AddXApi runs first. A module registering its own copy would run request validation twice.
    public static IServiceCollection AddSharedApiConventions(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<ValidationActionFilter>();
            options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        });

        // Registered before any module handler, so the shared exceptions are mapped in one place.
        services.AddProblemDetails();
        services.AddExceptionHandler<SharedExceptionHandler>();

        return services;
    }
}
