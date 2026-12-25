using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Bookings.Application.Bookings;

public sealed class BookingQueryService
{
    private readonly IBookingRepository _bookings;
    private readonly BookingViewBuilder _views;
    private readonly IClock _clock;

    public BookingQueryService(IBookingRepository bookings, BookingViewBuilder views, IClock clock)
    {
        _bookings = bookings;
        _views = views;
        _clock = clock;
    }

    public async Task<BookingPage> ListAsync(
        Guid userId, BookingRole role, BookingGroup group, int page, int pageSize, CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;
        var (items, total) = await _bookings.ListAsync(userId, role, group, page, pageSize, now, cancellationToken);

        return new BookingPage(await _views.BuildAsync(items, userId, now, cancellationToken), page, pageSize, total);
    }

    public async Task<BookingView> GetAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken)
    {
        var booking = await _bookings.FindAsync(bookingId, cancellationToken);
        if (booking?.RoleOf(userId) is null)
            throw new BookingNotFoundException();

        return await _views.BuildAsync(booking, userId, _clock.UtcNow, cancellationToken);
    }
}
