using Microsoft.EntityFrameworkCore;
using WorkHarbor.Messages.Domain.Entities;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Messages.Infrastructure.Persistence;

public sealed class MessagesModuleDbContext : ModuleDbContext
{
    public const string Schema = "messages";

    public MessagesModuleDbContext(DbContextOptions<MessagesModuleDbContext> options, IClock clock)
        : base(options, clock, Schema)
    {
    }

    public DbSet<ConversationEntity> Conversations => Set<ConversationEntity>();

    public DbSet<MessageEntity> Messages => Set<MessageEntity>();
}
