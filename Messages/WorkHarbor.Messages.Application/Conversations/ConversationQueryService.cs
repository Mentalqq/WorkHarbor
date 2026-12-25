using WorkHarbor.Identity.Contracts;

namespace WorkHarbor.Messages.Application.Conversations;

public sealed class ConversationQueryService
{
    private readonly IConversationRepository _conversations;
    private readonly BookingAccess _access;
    private readonly IAccountLookup _accounts;

    public ConversationQueryService(IConversationRepository conversations, BookingAccess access, IAccountLookup accounts)
    {
        _conversations = conversations;
        _access = access;
        _accounts = accounts;
    }

    public async Task<ConversationPage> ListAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var (items, total) = await _conversations.ListAsync(userId, page, pageSize, cancellationToken);
        var others = items.Select(item => item.Conversation.OtherUserId(userId)).Distinct().ToList();
        var cards = await _accounts.FindManyAsync(others, cancellationToken);

        var summaries = items.Select(item =>
        {
            var (conversation, last) = item;
            var otherUserId = conversation.OtherUserId(userId);
            var card = cards.GetValueOrDefault(otherUserId);

            return new ConversationSummary(
                conversation.BookingId,
                new ConversationParty(otherUserId, card?.FullName, card?.PhotoFileId, card?.ExternalPhotoUrl),
                new LastMessageView(last.Body, last.CreatedAt, last.SenderUserId == userId),
                conversation.UnreadCountFor(userId));
        }).ToList();

        return new ConversationPage(summaries, page, pageSize, total);
    }

    public async Task<MessageThread> GetMessagesAsync(
        Guid userId, Guid bookingId, long? after, long? before, int limit, CancellationToken cancellationToken)
    {
        var booking = await _access.RequireParticipantAsync(userId, bookingId, cancellationToken);
        var conversation = await _conversations.FindAsync(bookingId, cancellationToken);
        if (conversation is null)
            return new MessageThread([], 0, booking.CanSendMessages);

        var messages = await _conversations.ListMessagesAsync(conversation.Id, after, before, limit, cancellationToken);

        return new MessageThread(
            messages.Select(message => MessageViews.From(message, userId)).ToList(),
            conversation.ReadSequenceOf(conversation.OtherUserId(userId)),
            booking.CanSendMessages);
    }

    public Task<long> CountUnreadAsync(Guid userId, CancellationToken cancellationToken) =>
        _conversations.CountUnreadAsync(userId, cancellationToken);
}
