using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Enums;

namespace WorkHarbor.Bookings.Application.Bookings;

public interface IBookingRepository
{
    Task<BookingEntity?> FindAsync(Guid bookingId, CancellationToken cancellationToken);

    Task<BookingEntity?> FindForUpdateAsync(Guid bookingId, CancellationToken cancellationToken);

    void Add(BookingEntity booking);

    // Overdue holds count as past, whatever status is stored.
    Task<(IReadOnlyList<BookingEntity> Items, int Total)> ListAsync(
        Guid userId, BookingRole role, BookingGroup group, int page, int pageSize, DateTime now,
        CancellationToken cancellationToken);

    // Bookings of a blocking status that overlap [from, to); overdue holds are left out.
    Task<IReadOnlyList<BookingEntity>> ListBlockingAsync(
        Guid specialistId, DateTime from, DateTime to, DateTime now, CancellationToken cancellationToken);

    Task<int> CountOpenHoldsAsync(Guid clientUserId, DateTime now, CancellationToken cancellationToken);

    // Written to the store at once, ahead of any pending change, so an overdue hold no longer occupies the calendar.
    Task ExpireOverdueHoldsAsync(Guid specialistId, DateTime now, CancellationToken cancellationToken);

    Task<int> ExpireAllOverdueHoldsAsync(DateTime now, CancellationToken cancellationToken);
}
