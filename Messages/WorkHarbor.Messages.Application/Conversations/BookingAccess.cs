using WorkHarbor.Bookings.Contracts;

namespace WorkHarbor.Messages.Application.Conversations;

public sealed class BookingAccess
{
    private readonly IBookingLookup _bookings;

    public BookingAccess(IBookingLookup bookings)
    {
        _bookings = bookings;
    }

    // Someone else's booking is indistinguishable from a missing one.
    public async Task<BookingLookupResult> RequireParticipantAsync(
        Guid userId, Guid bookingId, CancellationToken cancellationToken)
    {
        var booking = await _bookings.FindAsync(bookingId, cancellationToken);
        if (booking is null || (booking.ClientUserId != userId && booking.SpecialistUserId != userId))
            throw new ConversationNotFoundException();

        return booking;
    }
}
