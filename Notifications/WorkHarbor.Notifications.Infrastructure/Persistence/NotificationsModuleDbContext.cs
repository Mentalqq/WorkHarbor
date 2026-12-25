using Microsoft.EntityFrameworkCore;
using WorkHarbor.Notifications.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Notifications.Infrastructure.Persistence;

public sealed class NotificationsModuleDbContext : ModuleDbContext
{
    public const string Schema = "notifications";

    public NotificationsModuleDbContext(DbContextOptions<NotificationsModuleDbContext> options, IClock clock)
        : base(options, clock, Schema)
    {
    }

    public DbSet<NotificationPreferenceEntity> NotificationPreferences => Set<NotificationPreferenceEntity>();
}
