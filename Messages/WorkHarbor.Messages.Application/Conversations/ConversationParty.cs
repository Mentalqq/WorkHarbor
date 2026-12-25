namespace WorkHarbor.Messages.Application.Conversations;

public sealed record ConversationParty(Guid UserId, string? FullName, Guid? PhotoFileId, string? ExternalPhotoUrl);
