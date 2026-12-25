namespace WorkHarbor.Bookings.Domain.Enums;

// Stored as int and written into the overlap constraint and index filters: never renumber.
public enum BookingStatus
{
    Held = 1,
    Confirmed = 2,
    InProgress = 3,
    Done = 4,
    Declined = 5,
    CancelledByClient = 6,
    CancelledBySpecialist = 7,
    Expired = 8,
    NotStarted = 9,
}
