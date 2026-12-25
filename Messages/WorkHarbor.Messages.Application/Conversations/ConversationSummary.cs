namespace WorkHarbor.Messages.Application.Conversations;

public sealed record ConversationSummary(
    Guid BookingId, ConversationParty OtherParty, LastMessageView LastMessage, long UnreadCount);
