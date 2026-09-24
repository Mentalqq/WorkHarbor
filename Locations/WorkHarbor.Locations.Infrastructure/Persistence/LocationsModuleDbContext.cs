using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Locations.Infrastructure.Persistence;

public sealed class LocationsModuleDbContext : DbContext
{
    public const string Schema = "locations";

    private readonly IClock _clock;

    public LocationsModuleDbContext(DbContextOptions<LocationsModuleDbContext> options, IClock clock)
        : base(options)
    {
        _clock = clock;
    }

    public DbSet<CountryEntity> Countries => Set<CountryEntity>();

    public DbSet<RegionEntity> Regions => Set<RegionEntity>();

    public DbSet<CityEntity> Cities => Set<CityEntity>();

    public DbSet<CitySuggestionEntity> CitySuggestions => Set<CitySuggestionEntity>();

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

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.UseUtcDateTimes();
}
