namespace WorkHarbor.Messages.Api;

public sealed record SendMessageRequest(Guid? ClientMessageId, string? Body);
