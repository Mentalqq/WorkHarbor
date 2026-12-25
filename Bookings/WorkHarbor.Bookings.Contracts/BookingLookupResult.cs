namespace WorkHarbor.Bookings.Contracts;

public sealed record BookingLookupResult(Guid BookingId, Guid ClientUserId, Guid SpecialistUserId, bool CanSendMessages);
