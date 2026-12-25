using Microsoft.EntityFrameworkCore;
using WorkHarbor.Messages.Application.Conversations;
using WorkHarbor.Messages.Domain.Entities;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Messages.Infrastructure.Persistence.Repositories;

public sealed class ConversationRepository : IConversationRepository
{
    private readonly MessagesModuleDbContext _db;
    private readonly IClock _clock;

    public ConversationRepository(MessagesModuleDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public Task<ConversationEntity?> FindAsync(Guid bookingId, CancellationToken cancellationToken) =>
        _db.Conversations.AsNoTracking().SingleOrDefaultAsync(c => c.BookingId == bookingId, cancellationToken);

    // Raw because EF has no ON CONFLICT; it bypasses the save-time stamping, so created_at is passed in.
    public Task CreateIfMissingAsync(ConversationEntity conversation, CancellationToken cancellationToken) =>
        _db.Database.ExecuteSqlAsync(
            $"""
            INSERT INTO messages.conversations
                (id, booking_id, client_user_id, specialist_user_id, last_sequence, client_read_sequence,
                 specialist_read_sequence, created_at)
            VALUES
                ({conversation.Id}, {conversation.BookingId}, {conversation.ClientUserId}, {conversation.SpecialistUserId},
                 0, 0, 0, {_clock.UtcNow})
            ON CONFLICT (booking_id) DO NOTHING
            """,
            cancellationToken);

    // xmin is not part of *, and EF needs it as the row version.
    public async Task<ConversationEntity?> LockAsync(Guid bookingId, CancellationToken cancellationToken) =>
        (await _db.Conversations
            .FromSql($"SELECT *, xmin FROM messages.conversations WHERE booking_id = {bookingId} FOR UPDATE")
            .ToListAsync(cancellationToken))
        .SingleOrDefault();

    public void Add(MessageEntity message) => _db.Messages.Add(message);

    public Task<MessageEntity?> FindSentAsync(
        Guid conversationId, Guid senderUserId, Guid clientMessageId, CancellationToken cancellationToken) =>
        _db.Messages.AsNoTracking().SingleOrDefaultAsync(
            m => m.ConversationId == conversationId && m.SenderUserId == senderUserId && m.ClientMessageId == clientMessageId,
            cancellationToken);

    public async Task<IReadOnlyList<MessageEntity>> ListMessagesAsync(
        Guid conversationId, long? after, long? before, int limit, CancellationToken cancellationToken)
    {
        var messages = _db.Messages.AsNoTracking().Where(m => m.ConversationId == conversationId);

        if (after is { } from)
            return await messages.Where(m => m.Sequence > from).OrderBy(m => m.Sequence).Take(limit)
                .ToListAsync(cancellationToken);

        if (before is { } to)
            messages = messages.Where(m => m.Sequence < to);

        var latest = await messages.OrderByDescending(m => m.Sequence).Take(limit).ToListAsync(cancellationToken);
        latest.Reverse();

        return latest;
    }

    public async Task<(IReadOnlyList<(ConversationEntity Conversation, MessageEntity LastMessage)> Items, int Total)> ListAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var mine = Mine(userId);
        var total = await mine.CountAsync(cancellationToken);

        var rows = await mine
            .Join(
                _db.Messages.AsNoTracking(),
                c => new { ConversationId = c.Id, Sequence = c.LastSequence },
                m => new { m.ConversationId, m.Sequence },
                (c, m) => new { Conversation = c, LastMessage = m })
            .OrderByDescending(row => row.Conversation.LastMessageAt)
            .ThenByDescending(row => row.Conversation.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (rows.Select(row => (row.Conversation, row.LastMessage)).ToList(), total);
    }

    public Task<long> CountUnreadAsync(Guid userId, CancellationToken cancellationToken) =>
        Mine(userId).SumAsync(
            c => c.LastSequence - (c.ClientUserId == userId ? c.ClientReadSequence : c.SpecialistReadSequence),
            cancellationToken);

    private IQueryable<ConversationEntity> Mine(Guid userId) =>
        _db.Conversations.AsNoTracking().Where(c => c.ClientUserId == userId || c.SpecialistUserId == userId);
}
