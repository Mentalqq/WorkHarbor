using WorkHarbor.Bookings.Domain.Enums;

namespace WorkHarbor.Bookings.Domain.Rules;

public sealed class BookingActionNotAllowedException(BookingStatus status)
    : Exception($"This action is not allowed while the booking is {status}.");
