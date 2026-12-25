namespace WorkHarbor.Bookings.Domain.Entities;

public sealed record NewBooking(
    Guid ClientUserId,
    Guid SpecialistId,
    Guid SpecialistUserId,
    Guid CatalogServiceId,
    string ServiceKey,
    string ServiceName,
    decimal Price,
    string CurrencyCode,
    DateTime StartsAt,
    string TimeZoneId,
    string City,
    string Address,
    string? Note);
