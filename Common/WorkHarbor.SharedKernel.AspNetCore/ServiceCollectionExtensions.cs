using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using WorkHarbor.SharedKernel.Json;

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

        services.ConfigureHttpJsonOptions(options => AddWireConverters(options.SerializerOptions));
        services.Configure<JsonOptions>(options => AddWireConverters(options.JsonSerializerOptions));

        // Registered before any module handler, so the shared exceptions are mapped in one place.
        services.AddProblemDetails();
        services.AddExceptionHandler<SharedExceptionHandler>();

        return services;
    }

    private static void AddWireConverters(JsonSerializerOptions options)
    {
        options.Converters.Add(new UtcDateTimeJsonConverter());
        options.Converters.Add(new TimeOnlyJsonConverter());
    }
}
