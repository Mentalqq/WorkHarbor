using Microsoft.EntityFrameworkCore;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence;

public sealed class SpecialistsModuleDbContext : ModuleDbContext
{
    public const string Schema = "specialists";

    public SpecialistsModuleDbContext(DbContextOptions<SpecialistsModuleDbContext> options, IClock clock)
        : base(options, clock, Schema)
    {
    }

    public DbSet<SpecialistProfileEntity> SpecialistProfiles => Set<SpecialistProfileEntity>();

    public DbSet<SavedSpecialistEntity> SavedSpecialists => Set<SavedSpecialistEntity>();

    public DbSet<SpecialistPhotoEntity> SpecialistPhotos => Set<SpecialistPhotoEntity>();

    public DbSet<AvailabilityWindowEntity> AvailabilityWindows => Set<AvailabilityWindowEntity>();

    public DbSet<SpecialistPaymentMethodEntity> SpecialistPaymentMethods => Set<SpecialistPaymentMethodEntity>();

    public DbSet<TradeEntity> Trades => Set<TradeEntity>();

    public DbSet<CatalogServiceEntity> CatalogServices => Set<CatalogServiceEntity>();

    public DbSet<SpecialistTradeEntity> SpecialistTrades => Set<SpecialistTradeEntity>();

    public DbSet<SpecialistServiceEntity> SpecialistServices => Set<SpecialistServiceEntity>();
}
