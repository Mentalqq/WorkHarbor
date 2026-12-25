using WorkHarbor.Messages.Application.Conversations;

namespace WorkHarbor.Messages.Api;

public sealed record ConversationResponse(
    Guid BookingId, ConversationPartyResponse OtherParty, LastMessageResponse LastMessage, long UnreadCount)
{
    public static ConversationResponse From(ConversationSummary summary) =>
        new(
            summary.BookingId,
            new ConversationPartyResponse(
                summary.OtherParty.UserId, summary.OtherParty.FullName, summary.OtherParty.PhotoFileId,
                summary.OtherParty.ExternalPhotoUrl),
            new LastMessageResponse(summary.LastMessage.Body, summary.LastMessage.SentAt, summary.LastMessage.IsMine),
            summary.UnreadCount);
}
