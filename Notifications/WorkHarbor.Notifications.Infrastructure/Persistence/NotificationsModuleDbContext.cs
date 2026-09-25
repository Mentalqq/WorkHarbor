using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WorkHarbor.Notifications.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Notifications.Infrastructure.Persistence;

public sealed class NotificationsModuleDbContext : DbContext
{
    public const string Schema = "notifications";

    private readonly IClock _clock;

    public NotificationsModuleDbContext(DbContextOptions<NotificationsModuleDbContext> options, IClock clock)
        : base(options)
    {
        _clock = clock;
    }

    public DbSet<NotificationPreferenceEntity> NotificationPreferences => Set<NotificationPreferenceEntity>();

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
