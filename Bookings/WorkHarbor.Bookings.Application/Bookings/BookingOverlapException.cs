namespace WorkHarbor.Bookings.Application.Bookings;

public sealed class BookingOverlapException() : Exception("This time overlaps another booking.");
