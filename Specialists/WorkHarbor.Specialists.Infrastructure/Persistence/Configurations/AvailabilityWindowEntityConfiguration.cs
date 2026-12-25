using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class AvailabilityWindowEntityConfiguration : IEntityTypeConfiguration<AvailabilityWindowEntity>
{
    public void Configure(EntityTypeBuilder<AvailabilityWindowEntity> builder)
    {
        builder.HasKey(w => w.Id);

        builder.HasOne<SpecialistProfileEntity>().WithMany().HasForeignKey(w => w.SpecialistProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(w => w.DayOfWeek).HasConversion<int>().IsRequired();
        builder.Property(w => w.StartTime).IsRequired();
        builder.Property(w => w.EndTime).IsRequired();

        builder.HasIndex(w => new { w.SpecialistProfileId, w.DayOfWeek }).HasDatabaseName("ix_availability_windows_specialist_profile_id_day_of_week");
    }
}
