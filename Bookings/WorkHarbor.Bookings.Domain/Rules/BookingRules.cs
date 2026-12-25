using WorkHarbor.Bookings.Domain.Enums;

namespace WorkHarbor.Bookings.Domain.Rules;

public static class BookingRules
{
    public const int HoldMinutes = 60;
    public const int HoldLifetimeHours = 24;
    public const int MaxDaysAhead = 60;
    public const int MaxOpenHoldsPerClient = 5;
    public const int MinDurationMinutes = 15;
    public const int MaxDurationMinutes = 1440;

    // The overlap constraint in BookingOverlapConstraint lists the same statuses.
    public static readonly IReadOnlyList<BookingStatus> BlockingStatuses =
        [BookingStatus.Held, BookingStatus.Confirmed, BookingStatus.InProgress];

    public static BookingStatus EffectiveStatus(BookingStatus status, DateTime? expiresAt, DateTime now) =>
        status == BookingStatus.Held && expiresAt <= now ? BookingStatus.Expired : status;

    public static bool IsBlocking(BookingStatus effectiveStatus) => BlockingStatuses.Contains(effectiveStatus);

    public static bool IsCancelled(BookingStatus status) =>
        status is BookingStatus.CancelledByClient or BookingStatus.CancelledBySpecialist;

    public static bool CanSendMessages(BookingStatus effectiveStatus) =>
        !IsCancelled(effectiveStatus) && effectiveStatus is not (BookingStatus.Declined or BookingStatus.Expired);

    public static bool ShowsAddressToSpecialist(BookingStatus effectiveStatus) =>
        effectiveStatus is BookingStatus.Confirmed or BookingStatus.InProgress or BookingStatus.Done;
}
