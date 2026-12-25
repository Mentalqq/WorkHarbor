namespace WorkHarbor.Bookings.Application.Bookings;

public sealed class AnotherJobInProgressException() : Exception("Another job is already in progress.");
