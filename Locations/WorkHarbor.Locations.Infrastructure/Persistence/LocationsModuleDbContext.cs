using Microsoft.EntityFrameworkCore;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Locations.Infrastructure.Persistence;

public sealed class LocationsModuleDbContext : ModuleDbContext
{
    public const string Schema = "locations";

    public LocationsModuleDbContext(DbContextOptions<LocationsModuleDbContext> options, IClock clock)
        : base(options, clock, Schema)
    {
    }

    public DbSet<CountryEntity> Countries => Set<CountryEntity>();

    public DbSet<RegionEntity> Regions => Set<RegionEntity>();

    public DbSet<CityEntity> Cities => Set<CityEntity>();

    public DbSet<CitySuggestionEntity> CitySuggestions => Set<CitySuggestionEntity>();
}
