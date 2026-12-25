using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkHarbor.Messages.Domain.Entities;

namespace WorkHarbor.Messages.Infrastructure.Persistence.Configurations;

public sealed class MessageEntityConfiguration : IEntityTypeConfiguration<MessageEntity>
{
    public const string UniqueSequenceIndexName = "ux_messages_conversation_id_sequence";
    public const string UniqueClientMessageIndexName = "ux_messages_conversation_id_sender_user_id_client_message_id";

    public void Configure(EntityTypeBuilder<MessageEntity> builder)
    {
        builder.HasKey(m => m.Id);

        builder.HasOne<ConversationEntity>().WithMany().HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(m => m.Sequence).IsRequired();
        builder.Property(m => m.SenderUserId).IsRequired();
        builder.Property(m => m.ClientMessageId).IsRequired();
        builder.Property(m => m.Body).HasMaxLength(MessageEntity.MaxBodyLength).IsRequired();

        builder.HasIndex(m => new { m.ConversationId, m.Sequence })
            .IsUnique()
            .HasDatabaseName(UniqueSequenceIndexName);
        builder.HasIndex(m => new { m.ConversationId, m.SenderUserId, m.ClientMessageId })
            .IsUnique()
            .HasDatabaseName(UniqueClientMessageIndexName);
    }
}
