using WorkHarbor.Messages.Domain.Entities;

namespace WorkHarbor.Messages.Application.Conversations;

public interface IConversationRepository
{
    Task<ConversationEntity?> FindAsync(Guid bookingId, CancellationToken cancellationToken);

    // Does nothing when the booking already has a conversation, including one a parallel request is just creating.
    Task CreateIfMissingAsync(ConversationEntity conversation, CancellationToken cancellationToken);

    // Call inside a transaction: the row stays locked until it ends, so numbers are committed in order, without gaps.
    Task<ConversationEntity?> LockAsync(Guid bookingId, CancellationToken cancellationToken);

    void Add(MessageEntity message);

    Task<MessageEntity?> FindSentAsync(
        Guid conversationId, Guid senderUserId, Guid clientMessageId, CancellationToken cancellationToken);

    // Oldest first. With `after` the first `limit` past it, otherwise the last `limit` before `before`.
    Task<IReadOnlyList<MessageEntity>> ListMessagesAsync(
        Guid conversationId, long? after, long? before, int limit, CancellationToken cancellationToken);

    // Latest conversation first, each with its last message.
    Task<(IReadOnlyList<(ConversationEntity Conversation, MessageEntity LastMessage)> Items, int Total)> ListAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken);

    Task<long> CountUnreadAsync(Guid userId, CancellationToken cancellationToken);
}
