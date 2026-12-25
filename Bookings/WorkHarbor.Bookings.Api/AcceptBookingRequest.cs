namespace WorkHarbor.Bookings.Api;

public sealed record AcceptBookingRequest(int? DurationMinutes, decimal? Price);
