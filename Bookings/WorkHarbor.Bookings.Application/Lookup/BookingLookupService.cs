using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.Bookings.Contracts;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Bookings.Application.Lookup;

public sealed class BookingLookupService : IBookingLookup
{
    private readonly IBookingRepository _bookings;
    private readonly IClock _clock;

    public BookingLookupService(IBookingRepository bookings, IClock clock)
    {
        _bookings = bookings;
        _clock = clock;
    }

    public async Task<BookingLookupResult?> FindAsync(Guid bookingId, CancellationToken cancellationToken) =>
        await _bookings.FindAsync(bookingId, cancellationToken) is { } booking
            ? new BookingLookupResult(
                booking.Id, booking.ClientUserId, booking.SpecialistUserId, booking.CanSendMessages(_clock.UtcNow))
            : null;
}
