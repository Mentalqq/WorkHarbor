namespace WorkHarbor.Bookings.Domain.Rules;

public sealed class BookingActorNotAllowedException() : Exception("You cannot perform this action on the booking.");
