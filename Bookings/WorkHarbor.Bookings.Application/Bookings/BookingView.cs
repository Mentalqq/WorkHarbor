using WorkHarbor.Bookings.Domain.Enums;

namespace WorkHarbor.Bookings.Application.Bookings;

public sealed record BookingView(
    Guid Id,
    BookingStatus Status,
    BookingRole MyRole,
    Guid SpecialistId,
    BookingParty OtherParty,
    BookedService Service,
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
    bool CanStart);
