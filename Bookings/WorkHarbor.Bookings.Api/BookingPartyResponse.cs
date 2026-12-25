namespace WorkHarbor.Bookings.Api;

public sealed record BookingPartyResponse(Guid UserId, string? FullName, Guid? PhotoFileId, string? ExternalPhotoUrl);
