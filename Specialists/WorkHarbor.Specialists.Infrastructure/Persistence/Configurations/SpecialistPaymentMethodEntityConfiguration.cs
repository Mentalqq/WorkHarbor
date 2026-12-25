using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Configurations;

public sealed class SpecialistPaymentMethodEntityConfiguration : IEntityTypeConfiguration<SpecialistPaymentMethodEntity>
{
    public const string UniqueMethodIndexName = "ux_specialist_payment_methods_specialist_profile_id_method";

    public void Configure(EntityTypeBuilder<SpecialistPaymentMethodEntity> builder)
    {
        builder.HasKey(m => m.Id);

        builder.HasOne<SpecialistProfileEntity>().WithMany().HasForeignKey(m => m.SpecialistProfileId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(m => m.Method).HasConversion<int>().IsRequired();

        builder.HasIndex(m => new { m.SpecialistProfileId, m.Method })
            .IsUnique()
            .HasFilter(SoftDeleteFilter.Sql)
            .HasDatabaseName(UniqueMethodIndexName);
    }
}
