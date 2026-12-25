namespace WorkHarbor.Messages.Application.Conversations;

public sealed class ReadMarkService
{
    private readonly IConversationRepository _conversations;
    private readonly IMessagesUnitOfWork _unitOfWork;
    private readonly BookingAccess _access;

    public ReadMarkService(IConversationRepository conversations, IMessagesUnitOfWork unitOfWork, BookingAccess access)
    {
        _conversations = conversations;
        _unitOfWork = unitOfWork;
        _access = access;
    }

    public async Task MarkReadAsync(Guid userId, Guid bookingId, long sequence, CancellationToken cancellationToken)
    {
        await _access.RequireParticipantAsync(userId, bookingId, cancellationToken);

        // The same lock as sending, so a message arriving now does not turn this into a version conflict.
        await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            if (await _conversations.LockAsync(bookingId, token) is not { } conversation)
                return;

            conversation.MarkRead(userId, sequence);
            await _unitOfWork.SaveChangesAsync(token);
        }, cancellationToken);
    }
}
