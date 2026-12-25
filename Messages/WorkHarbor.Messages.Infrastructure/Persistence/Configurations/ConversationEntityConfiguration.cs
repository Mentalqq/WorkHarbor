using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Messages.Domain.Entities;

namespace WorkHarbor.Messages.Infrastructure.Persistence.Configurations;

public sealed class ConversationEntityConfiguration : IEntityTypeConfiguration<ConversationEntity>
{
    public void Configure(EntityTypeBuilder<ConversationEntity> builder)
    {
        builder.HasKey(c => c.Id);

        // No foreign keys: the booking and the accounts live in other modules.
        builder.Property(c => c.BookingId).IsRequired();
        builder.Property(c => c.ClientUserId).IsRequired();
        builder.Property(c => c.SpecialistUserId).IsRequired();
        builder.Property(c => c.LastSequence).IsRequired();
        builder.Property(c => c.ClientReadSequence).IsRequired();
        builder.Property(c => c.SpecialistReadSequence).IsRequired();

        // Unfiltered: it is the ON CONFLICT target, and conversations are never deleted.
        builder.HasIndex(c => c.BookingId).IsUnique();
        builder.HasIndex(c => new { c.ClientUserId, c.LastMessageAt });
        builder.HasIndex(c => new { c.SpecialistUserId, c.LastMessageAt });
    }
}
