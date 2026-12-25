using Microsoft.EntityFrameworkCore;
using WorkHarbor.Files.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Files.Infrastructure.Persistence;

public sealed class FilesModuleDbContext : ModuleDbContext
{
    public const string Schema = "files";

    public FilesModuleDbContext(DbContextOptions<FilesModuleDbContext> options, IClock clock)
        : base(options, clock, Schema)
    {
    }

    public DbSet<PublicPhotoEntity> PublicPhotos => Set<PublicPhotoEntity>();
}
