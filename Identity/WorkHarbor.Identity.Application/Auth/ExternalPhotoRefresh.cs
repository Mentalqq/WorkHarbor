namespace WorkHarbor.Identity.Application.Auth;

// A null Url is a real update (the provider now sends no picture); "no refresh" is the absence of this record.
public sealed record ExternalPhotoRefresh(string? Url);
