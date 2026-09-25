namespace WorkHarbor.Identity.Application.Auth;

public sealed record ExternalIdentity(string Subject, string? Email, string? FullName, string? PictureUrl);
