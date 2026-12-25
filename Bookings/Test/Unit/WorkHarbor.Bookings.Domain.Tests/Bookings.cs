using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Enums;

namespace WorkHarbor.Bookings.Domain.Tests;

internal static class Bookings
{
    public static readonly DateTime Now = new(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

    public static readonly Guid Client = Guid.CreateVersion7();

    public static readonly Guid Specialist = Guid.CreateVersion7();

    public static readonly Guid Stranger = Guid.CreateVersion7();

    public static NewBooking Draft(DateTime? startsAt = null, decimal price = 100m, string? note = null) =>
        new(Client, Guid.CreateVersion7(), Specialist, Guid.CreateVersion7(), "sink", "Sink installation", price, "EGP",
            startsAt ?? Now.AddDays(3), "Africa/Cairo", "Cairo", "1 Nile Street", note);

    public static BookingEntity Held(DateTime? startsAt = null) => BookingEntity.Create(Draft(startsAt), Now);

    public static BookingEntity In(BookingStatus status)
    {
        var booking = Held();
        switch (status)
        {
            case BookingStatus.Held:
                break;
            case BookingStatus.Declined:
                booking.Decline(Specialist, Now);
                break;
            case BookingStatus.CancelledByClient:
                booking.Cancel(Client, Now);
                break;
            default:
                booking.Accept(Specialist, 90, 250m, Now);
                if (status == BookingStatus.CancelledBySpecialist)
                    booking.Cancel(Specialist, Now);
                if (status is BookingStatus.InProgress or BookingStatus.Done)
                    booking.Start(Specialist, booking.StartsAt);
                if (status == BookingStatus.Done)
                    booking.Complete(Specialist, booking.StartsAt);
                break;
        }

        return booking;
    }
}
