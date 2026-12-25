namespace WorkHarbor.Messages.Application.Conversations;

public sealed record LastMessageView(string Body, DateTime SentAt, bool IsMine);
