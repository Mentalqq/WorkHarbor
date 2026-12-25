namespace WorkHarbor.Bookings.Api;

public sealed record CreateBookingRequest(Guid? SpecialistId, Guid? ServiceId, DateTime? StartsAt, string? Note);
