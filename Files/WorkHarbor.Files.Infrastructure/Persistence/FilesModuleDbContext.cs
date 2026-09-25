using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WorkHarbor.Files.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Files.Infrastructure.Persistence;

public sealed class FilesModuleDbContext : DbContext
{
    public const string Schema = "files";

    private readonly IClock _clock;

    public FilesModuleDbContext(DbContextOptions<FilesModuleDbContext> options, IClock clock)
        : base(options)
    {
        _clock = clock;
    }

    public DbSet<PublicPhotoEntity> PublicPhotos => Set<PublicPhotoEntity>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ChangeTracker.StampBaseEntities(_clock.UtcNow);
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ChangeTracker.StampBaseEntities(_clock.UtcNow);
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.ApplyBaseEntityConventions();
    }
}
