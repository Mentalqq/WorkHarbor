using WorkHarbor.Bookings.Domain.Entities;
using WorkHarbor.Bookings.Domain.Enums;
using WorkHarbor.Identity.Contracts;

namespace WorkHarbor.Bookings.Application.Bookings;

public sealed class BookingViewBuilder
{
    private readonly IAccountLookup _accounts;

    public BookingViewBuilder(IAccountLookup accounts)
    {
        _accounts = accounts;
    }

    public async Task<BookingView> BuildAsync(
        BookingEntity booking, Guid viewerUserId, DateTime now, CancellationToken cancellationToken) =>
        (await BuildAsync([booking], viewerUserId, now, cancellationToken))[0];

    // The viewer must take part in every booking given.
    public async Task<IReadOnlyList<BookingView>> BuildAsync(
        IReadOnlyList<BookingEntity> bookings, Guid viewerUserId, DateTime now, CancellationToken cancellationToken)
    {
        if (bookings.Count == 0)
            return [];

        var others = bookings.Select(booking => OtherUserId(booking, viewerUserId)).Distinct().ToList();
        var cards = await _accounts.FindManyAsync(others, cancellationToken);

        return bookings.Select(booking => View(booking, viewerUserId, now, cards)).ToList();
    }

    private static Guid OtherUserId(BookingEntity booking, Guid viewerUserId) =>
        booking.RoleOf(viewerUserId) == BookingRole.Client ? booking.SpecialistUserId : booking.ClientUserId;

    private static BookingView View(
        BookingEntity booking, Guid viewerUserId, DateTime now, IReadOnlyDictionary<Guid, AccountCard> cards)
    {
        var role = booking.RoleOf(viewerUserId)
            ?? throw new InvalidOperationException($"The viewer takes no part in booking {booking.Id}.");
        var otherUserId = OtherUserId(booking, viewerUserId);
        var card = cards.GetValueOrDefault(otherUserId);

        return new BookingView(
            booking.Id,
            booking.EffectiveStatus(now),
            role,
            booking.SpecialistId,
            new BookingParty(otherUserId, card?.FullName, card?.PhotoFileId, card?.ExternalPhotoUrl),
            new BookedService(booking.CatalogServiceId, booking.ServiceKey, booking.ServiceName),
            booking.Price,
            booking.CurrencyCode,
            booking.StartsAt,
            booking.EndsAt,
            booking.ExpiresAt,
            booking.TimeZoneId,
            booking.City,
            booking.AddressFor(viewerUserId, now),
            booking.Note,
            booking.CanSendMessages(now));
    }
}
