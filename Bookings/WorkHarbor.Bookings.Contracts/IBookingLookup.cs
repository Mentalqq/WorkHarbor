namespace WorkHarbor.Bookings.Contracts;

public interface IBookingLookup
{
    Task<BookingLookupResult?> FindAsync(Guid bookingId, CancellationToken cancellationToken);
}
