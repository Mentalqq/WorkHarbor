using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WorkHarbor.Files.Application.Photos;
using WorkHarbor.Files.Contracts;

namespace WorkHarbor.Files.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFilesApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<FilesOptions>()
            .Bind(configuration.GetSection(FilesOptions.SectionName))
            .Validate(o => o.MaxUploadBytes > 0, "Files:MaxUploadBytes must be positive.")
            .Validate(o => o.MaxSourceLongSide > 0, "Files:MaxSourceLongSide must be positive.")
            .Validate(o => o.MaxSourcePixels > 0, "Files:MaxSourcePixels must be positive.")
            .Validate(o => o.SweepInterval > TimeSpan.Zero, "Files:SweepInterval must be positive.")
            .Validate(o => o.OrphanMaxAge > TimeSpan.Zero, "Files:OrphanMaxAge must be positive.")
            .ValidateOnStart();
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<FilesOptions>>().Value);

        services.AddScoped<IFileStorage, FileStorage>();
        services.AddScoped<UnattachedPhotoDeleter>();
        services.AddScoped<OrphanSweeper>();

        return services;
    }
}
