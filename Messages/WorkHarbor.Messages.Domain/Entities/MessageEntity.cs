using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Messages.Domain.Entities;

public sealed class MessageEntity : BaseEntity
{
    public const int MaxBodyLength = 2000;

    public Guid ConversationId { get; private set; }

    public long Sequence { get; private set; }

    public Guid SenderUserId { get; private set; }

    public Guid ClientMessageId { get; private set; }

    public string Body { get; private set; }

    private MessageEntity(Guid conversationId, long sequence, Guid senderUserId, Guid clientMessageId, string body)
    {
        ConversationId = conversationId;
        Sequence = sequence;
        SenderUserId = senderUserId;
        ClientMessageId = clientMessageId;
        Body = body;
    }

    // Only ConversationEntity.Append numbers messages.
    internal static MessageEntity Create(
        Guid conversationId, long sequence, Guid senderUserId, Guid clientMessageId, string body)
    {
        if (clientMessageId == Guid.Empty)
            throw new DomainRuleViolationException("A message carries the sender's message id.");

        var text = body.Trim();
        if (text.Length is 0 or > MaxBodyLength)
            throw new DomainRuleViolationException($"A message has 1 to {MaxBodyLength} characters.");

        return new MessageEntity(conversationId, sequence, senderUserId, clientMessageId, text);
    }
}
