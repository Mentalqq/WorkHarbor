using WorkHarbor.Bookings.Application.Bookings;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Bookings.Api;

public sealed record BookingResponse(
    Guid Id,
    string Status,
    string MyRole,
    Guid SpecialistId,
    BookingPartyResponse OtherParty,
    BookedServiceResponse Service,
    decimal Price,
    string CurrencyCode,
    DateTime StartsAt,
    DateTime EndsAt,
    DateTime? ExpiresAt,
    string TimeZoneId,
    string City,
    string? Address,
    string? Note,
    bool CanMessage,
    bool CanStart)
{
    public static BookingResponse From(BookingView view) =>
        new(
            view.Id,
            EnumWireFormat.ToWire(view.Status),
            EnumWireFormat.ToWire(view.MyRole),
            view.SpecialistId,
            new BookingPartyResponse(
                view.OtherParty.UserId, view.OtherParty.FullName, view.OtherParty.PhotoFileId, view.OtherParty.ExternalPhotoUrl),
            new BookedServiceResponse(view.Service.CatalogServiceId, view.Service.Key, view.Service.Name),
            view.Price,
            view.CurrencyCode,
            view.StartsAt,
            view.EndsAt,
            view.ExpiresAt,
            view.TimeZoneId,
            view.City,
            view.Address,
            view.Note,
            view.CanMessage,
            view.CanStart);
}
