namespace WorkHarbor.Identity.Api;

public sealed record SessionIdentity(Guid UserId, Guid AuthCredentialId, Guid SessionId);
