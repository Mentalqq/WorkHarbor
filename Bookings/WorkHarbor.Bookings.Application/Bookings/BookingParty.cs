namespace WorkHarbor.Bookings.Application.Bookings;

public sealed record BookingParty(Guid UserId, string? FullName, Guid? PhotoFileId, string? ExternalPhotoUrl);
