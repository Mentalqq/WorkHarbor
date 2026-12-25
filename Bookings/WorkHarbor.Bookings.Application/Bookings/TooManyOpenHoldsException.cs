namespace WorkHarbor.Bookings.Application.Bookings;

public sealed class TooManyOpenHoldsException() : Exception("You already have the maximum number of open requests.");
