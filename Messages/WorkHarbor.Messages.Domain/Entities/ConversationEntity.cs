using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Messages.Domain.Entities;

// Every message a side sends also marks that side read up to it, so all that is past a read mark came from the other side.
public sealed class ConversationEntity : BaseEntity
{
    public Guid BookingId { get; private set; }

    public Guid ClientUserId { get; private set; }

    public Guid SpecialistUserId { get; private set; }

    public long LastSequence { get; private set; }

    public DateTime? LastMessageAt { get; private set; }

    public long ClientReadSequence { get; private set; }

    public long SpecialistReadSequence { get; private set; }

    private ConversationEntity(Guid bookingId, Guid clientUserId, Guid specialistUserId)
    {
        BookingId = bookingId;
        ClientUserId = clientUserId;
        SpecialistUserId = specialistUserId;
    }

    public static ConversationEntity Open(Guid bookingId, Guid clientUserId, Guid specialistUserId)
    {
        if (bookingId == Guid.Empty || clientUserId == Guid.Empty || specialistUserId == Guid.Empty)
            throw new DomainRuleViolationException("A conversation belongs to a booking with two participants.");
        if (clientUserId == specialistUserId)
            throw new DomainRuleViolationException("A conversation has two different participants.");

        return new ConversationEntity(bookingId, clientUserId, specialistUserId);
    }

    public MessageEntity Append(Guid senderUserId, Guid clientMessageId, string body, DateTime now)
    {
        EnsureParticipant(senderUserId);
        var message = MessageEntity.Create(Id, LastSequence + 1, senderUserId, clientMessageId, body);

        LastSequence = message.Sequence;
        LastMessageAt = now;
        SetReadSequence(senderUserId, message.Sequence);

        return message;
    }

    // Never moves backwards, never past the last message.
    public void MarkRead(Guid userId, long sequence)
    {
        EnsureParticipant(userId);

        SetReadSequence(userId, Math.Max(ReadSequenceOf(userId), Math.Min(sequence, LastSequence)));
    }

    public Guid OtherUserId(Guid userId)
    {
        EnsureParticipant(userId);

        return userId == ClientUserId ? SpecialistUserId : ClientUserId;
    }

    public long ReadSequenceOf(Guid userId)
    {
        EnsureParticipant(userId);

        return userId == ClientUserId ? ClientReadSequence : SpecialistReadSequence;
    }

    public long UnreadCountFor(Guid userId) => LastSequence - ReadSequenceOf(userId);

    private void SetReadSequence(Guid userId, long sequence)
    {
        if (userId == ClientUserId)
            ClientReadSequence = sequence;
        else
            SpecialistReadSequence = sequence;
    }

    private void EnsureParticipant(Guid userId)
    {
        if (userId != ClientUserId && userId != SpecialistUserId)
            throw new DomainRuleViolationException("Only the client and the specialist take part in a conversation.");
    }
}
