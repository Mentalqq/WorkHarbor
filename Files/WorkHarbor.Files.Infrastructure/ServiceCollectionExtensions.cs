using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WorkHarbor.SharedKernel.Persistence;
using Microsoft.Extensions.Options;
using WorkHarbor.Files.Application;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Infrastructure.Persistence;
using WorkHarbor.Files.Infrastructure.Persistence.Repositories;
using WorkHarbor.Files.Infrastructure.Photos;
using WorkHarbor.Files.Infrastructure.Startup;
using WorkHarbor.Files.Infrastructure.Sweep;

namespace WorkHarbor.Files.Infrastructure;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringName = "Files";

    // The environment parameter mirrors the other modules' signature; the migration service reads it from the host itself.
    public static IServiceCollection AddFilesInfrastructure(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddDbContext<FilesModuleDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException($"Missing connection string '{ConnectionStringName}'.");

            options.UseModuleNpgsql<FilesModuleDbContext>(connectionString, FilesModuleDbContext.Schema);
        });
        services.AddHealthChecks().AddDbContextCheck<FilesModuleDbContext>();

        services.AddScoped<IPublicPhotoRepository, PublicPhotoRepository>();
        services.AddScoped<IFilesUnitOfWork, FilesUnitOfWork>();

        services.AddSingleton<IValidateOptions<ImageProcessingOptions>, ImageProcessingOptionsValidator>();
        services.AddOptions<ImageProcessingOptions>()
            .Bind(configuration.GetSection(ImageProcessingOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<ImageProcessingOptions>>().Value);
        services.AddSingleton<IImageProcessor, SkiaImageProcessor>();

        // Hosted services start in registration order: migration first, then the sweep that depends on the schema existing.
        services.AddHostedService<DatabaseMigrationHostedService>();
        services.AddHostedService<OrphanSweepHostedService>();

        return services;
    }
}
