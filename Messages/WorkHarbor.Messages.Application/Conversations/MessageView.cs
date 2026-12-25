namespace WorkHarbor.Messages.Application.Conversations;

public sealed record MessageView(Guid Id, Guid ClientMessageId, long Sequence, string Body, DateTime SentAt, bool IsMine);
