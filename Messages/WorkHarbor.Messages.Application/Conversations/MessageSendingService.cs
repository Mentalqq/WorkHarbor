using WorkHarbor.Messages.Domain.Entities;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Messages.Application.Conversations;

public sealed class MessageSendingService
{
    private readonly IConversationRepository _conversations;
    private readonly IMessagesUnitOfWork _unitOfWork;
    private readonly BookingAccess _access;
    private readonly IClock _clock;

    public MessageSendingService(
        IConversationRepository conversations, IMessagesUnitOfWork unitOfWork, BookingAccess access, IClock clock)
    {
        _conversations = conversations;
        _unitOfWork = unitOfWork;
        _access = access;
        _clock = clock;
    }

    public async Task<MessageView> SendAsync(
        Guid userId, Guid bookingId, Guid clientMessageId, string body, CancellationToken cancellationToken)
    {
        var booking = await _access.RequireParticipantAsync(userId, bookingId, cancellationToken);

        // A retry gets its message back even after the booking has closed.
        if (await _conversations.FindAsync(bookingId, cancellationToken) is { } open
            && await _conversations.FindSentAsync(open.Id, userId, clientMessageId, cancellationToken) is { } earlier)
            return MessageViews.From(earlier, userId);

        if (!booking.CanSendMessages)
            throw new MessagingClosedException();

        MessageEntity? sent = null;
        await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            await _conversations.CreateIfMissingAsync(
                ConversationEntity.Open(bookingId, booking.ClientUserId, booking.SpecialistUserId), token);
            var conversation = await _conversations.LockAsync(bookingId, token)
                ?? throw new InvalidOperationException($"The conversation of booking {bookingId} vanished.");

            // Looked up again under the lock: a parallel retry may have stored it meanwhile.
            sent = await _conversations.FindSentAsync(conversation.Id, userId, clientMessageId, token);
            if (sent is not null)
                return;

            sent = conversation.Append(userId, clientMessageId, body, _clock.UtcNow);
            _conversations.Add(sent);
            await _unitOfWork.SaveChangesAsync(token);
        }, cancellationToken);

        return MessageViews.From(sent ?? throw new InvalidOperationException("The unit of work did not run."), userId);
    }
}
