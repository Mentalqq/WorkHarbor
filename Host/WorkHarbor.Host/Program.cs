using Microsoft.AspNetCore.Authorization;
using Serilog;
using Serilog.Events;
using WorkHarbor.Bookings.Api;
using WorkHarbor.Bookings.Application;
using WorkHarbor.Bookings.Infrastructure;
using WorkHarbor.Files.Api;
using WorkHarbor.Files.Application;
using WorkHarbor.Files.Infrastructure;
using WorkHarbor.Identity.Api;
using WorkHarbor.Identity.Application;
using WorkHarbor.Identity.Infrastructure;
using WorkHarbor.Locations.Api;
using WorkHarbor.Locations.Application;
using WorkHarbor.Locations.Infrastructure;
using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.SharedKernel.Json;
using WorkHarbor.Messages.Api;
using WorkHarbor.Messages.Application;
using WorkHarbor.Messages.Infrastructure;
using WorkHarbor.Notifications.Api;
using WorkHarbor.Notifications.Application;
using WorkHarbor.Notifications.Infrastructure;
using WorkHarbor.Specialists.Api;
using WorkHarbor.Specialists.Application;
using WorkHarbor.Specialists.Infrastructure;

const string CorsPolicy = "app";

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, configuration) =>
    {
        configuration
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", "WorkHarbor")
            .WriteTo.Console();
    });

    builder.Services
        .AddSharedKernel()
        .AddSharedOpenApi()
        .AddSharedApiConventions()
        .AddIdentityApplication(builder.Configuration)
        .AddIdentityInfrastructure(builder.Configuration, builder.Environment)
        .AddIdentityApi(builder.Configuration)
        .AddLocationsApplication(builder.Configuration)
        .AddLocationsInfrastructure(builder.Configuration, builder.Environment)
        .AddLocationsApi(builder.Configuration)
        .AddSpecialistsApplication()
        .AddSpecialistsInfrastructure(builder.Configuration, builder.Environment)
        .AddSpecialistsApi()
        .AddFilesApplication(builder.Configuration)
        .AddFilesInfrastructure(builder.Configuration, builder.Environment)
        .AddFilesApi()
        .AddNotificationsApplication()
        .AddNotificationsInfrastructure(builder.Configuration, builder.Environment)
        .AddNotificationsApi()
        .AddBookingsApplication()
        .AddBookingsInfrastructure(builder.Configuration, builder.Environment)
        .AddBookingsApi()
        .AddMessagesApplication()
        .AddMessagesInfrastructure(builder.Configuration, builder.Environment)
        .AddMessagesApi();

    builder.Services.ConfigureHttpJsonOptions(options =>
    {
        options.SerializerOptions.Converters.Add(new UtcDateTimeJsonConverter());
        options.SerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
    });
    builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new UtcDateTimeJsonConverter());
        options.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
    });

    var corsOrigins = builder.Configuration.GetSection("Cors:Origins").GetChildren()
        .Select(origin => origin.Value).OfType<string>().ToArray();
    builder.Services.AddCors(options => options.AddPolicy(CorsPolicy, policy => policy
        .WithOrigins(corsOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

    builder.Services.AddAuthorization(options =>
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
    });

    var app = builder.Build();

    app.UseTrustedProxyHeaders();

    // Logs method/path/status only, never bodies, tokens or cookies.
    app.UseSerilogRequestLogging();

    // Order is the contract: proxy headers first (above), errors outermost, OpenAPI before auth, CORS before the rate limiter so a 429 carries CORS headers,
    // the rate limiter before authentication so a flood is refused before any token work.
    app.UseExceptionHandler();
    if (!app.Environment.IsDevelopment())
    {
        app.UseHsts();
        app.UseHttpsRedirection();
    }

    app.UseSharedOpenApi();
    app.UseCors(CorsPolicy);
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapSharedHealthChecks();
    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "WorkHarbor host terminated unexpectedly.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
