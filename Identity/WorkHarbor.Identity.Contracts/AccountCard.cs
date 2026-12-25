namespace WorkHarbor.Identity.Contracts;

public sealed record AccountCard(Guid UserId, string? FullName, Guid? PhotoFileId, string? ExternalPhotoUrl);
