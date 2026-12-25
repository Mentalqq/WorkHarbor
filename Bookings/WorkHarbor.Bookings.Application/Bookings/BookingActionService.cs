using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Bookings.Application.Bookings;

public sealed class BookingActionService
{
    private readonly IBookingRepository _bookings;
    private readonly IBookingsUnitOfWork _unitOfWork;
    private readonly BookingViewBuilder _views;
    private readonly IClock _clock;

    public BookingActionService(
        IBookingRepository bookings, IBookingsUnitOfWork unitOfWork, BookingViewBuilder views, IClock clock)
    {
        _bookings = bookings;
        _unitOfWork = unitOfWork;
        _views = views;
        _clock = clock;
    }

    public async Task<BookingView> AcceptAsync(
        Guid userId, Guid bookingId, int durationMinutes, decimal price, CancellationToken cancellationToken)
    {
        var specialistId = Participant(await _bookings.FindAsync(bookingId, cancellationToken), userId).SpecialistId;
        var now = _clock.UtcNow;
        BookingEntity? accepted = null;

        await _unitOfWork.ExecuteForSpecialistAsync(specialistId, async token =>
        {
            await _bookings.ExpireOverdueHoldsAsync(specialistId, now, token);

            // Loaded after the expiry write, which would otherwise leave a stale row version behind.
            var booking = Participant(await _bookings.FindForUpdateAsync(bookingId, token), userId);
            booking.Accept(userId, durationMinutes, price, now);

            var blocking = await _bookings.ListBlockingAsync(specialistId, booking.StartsAt, booking.EndsAt, now, token);
            if (blocking.Any(other => other.Id != booking.Id))
                throw new BookingOverlapException();

            await _unitOfWork.SaveChangesAsync(token);
            accepted = booking;
        }, cancellationToken);

        return await _views.BuildAsync(
            accepted ?? throw new InvalidOperationException("The unit of work did not run."), userId, now, cancellationToken);
    }

    public Task<BookingView> DeclineAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken) =>
        ChangeAsync(userId, bookingId, (booking, now) => booking.Decline(userId, now), cancellationToken);

    public Task<BookingView> CancelAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken) =>
        ChangeAsync(userId, bookingId, (booking, now) => booking.Cancel(userId, now), cancellationToken);

    public Task<BookingView> StartAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken) =>
        ChangeAsync(userId, bookingId, (booking, now) => booking.Start(userId, now), cancellationToken);

    public Task<BookingView> CompleteAsync(Guid userId, Guid bookingId, CancellationToken cancellationToken) =>
        ChangeAsync(userId, bookingId, (booking, now) => booking.Complete(userId, now), cancellationToken);

    private async Task<BookingView> ChangeAsync(
        Guid userId, Guid bookingId, Action<BookingEntity, DateTime> change, CancellationToken cancellationToken)
    {
        var booking = Participant(await _bookings.FindForUpdateAsync(bookingId, cancellationToken), userId);
        var now = _clock.UtcNow;

        change(booking, now);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _views.BuildAsync(booking, userId, now, cancellationToken);
    }

    // A booking the caller takes no part in is indistinguishable from a missing one.
    private static BookingEntity Participant(BookingEntity? booking, Guid userId) =>
        booking?.RoleOf(userId) is null ? throw new BookingNotFoundException() : booking;
}
