namespace WorkHarbor.Bookings.Application.Bookings;

public sealed record CreateBookingCommand(Guid SpecialistId, Guid ServiceId, DateTime StartsAt, string? Note);
