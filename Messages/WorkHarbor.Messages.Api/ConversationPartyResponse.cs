namespace WorkHarbor.Messages.Api;

public sealed record ConversationPartyResponse(Guid UserId, string? FullName, Guid? PhotoFileId, string? ExternalPhotoUrl);
