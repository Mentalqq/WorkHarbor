namespace WorkHarbor.Messages.Api;

public sealed record LastMessageResponse(string Body, DateTime SentAt, bool IsMine);
