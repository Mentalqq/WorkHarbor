using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Notifications.Domain.Entities;

namespace WorkHarbor.Notifications.Infrastructure.Persistence.Configurations;

public sealed class NotificationPreferenceEntityConfiguration : IEntityTypeConfiguration<NotificationPreferenceEntity>
{
    public const string UniqueCategoryIndexName = "ux_notification_preferences_user_id_category";

    public void Configure(EntityTypeBuilder<NotificationPreferenceEntity> builder)
    {
        builder.HasKey(p => p.Id);

        // No foreign key: the account lives in the Identity module.
        builder.Property(p => p.UserId).IsRequired();
        builder.Property(p => p.Category).HasConversion<int>().IsRequired();
        builder.Property(p => p.PushEnabled).IsRequired();
        builder.Property(p => p.SoundEnabled).IsRequired();

        builder.HasIndex(p => new { p.UserId, p.Category })
            .IsUnique()
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName(UniqueCategoryIndexName);
    }
}
