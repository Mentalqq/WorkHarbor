using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence;

public sealed class SpecialistsModuleDbContext : DbContext
{
    public const string Schema = "specialists";

    private readonly IClock _clock;

    public SpecialistsModuleDbContext(DbContextOptions<SpecialistsModuleDbContext> options, IClock clock)
        : base(options)
    {
        _clock = clock;
    }

    public DbSet<SpecialistProfileEntity> SpecialistProfiles => Set<SpecialistProfileEntity>();

    public DbSet<SpecialistPhotoEntity> SpecialistPhotos => Set<SpecialistPhotoEntity>();

    public DbSet<AvailabilityWindowEntity> AvailabilityWindows => Set<AvailabilityWindowEntity>();

    public DbSet<SpecialistPaymentMethodEntity> SpecialistPaymentMethods => Set<SpecialistPaymentMethodEntity>();

    public DbSet<TradeEntity> Trades => Set<TradeEntity>();

    public DbSet<CatalogServiceEntity> CatalogServices => Set<CatalogServiceEntity>();

    public DbSet<SpecialistTradeEntity> SpecialistTrades => Set<SpecialistTradeEntity>();

    public DbSet<SpecialistServiceEntity> SpecialistServices => Set<SpecialistServiceEntity>();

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
