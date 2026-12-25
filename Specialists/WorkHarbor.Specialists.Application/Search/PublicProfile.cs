using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Application.Search;

// Seen by other users: never add phone, e-mail or address.
public sealed record PublicProfile(
    Guid Id,
    string? FullName,
    Guid? PhotoFileId,
    string? ExternalPhotoUrl,
    string? BioSnippet,
    string? Bio,
    IReadOnlyList<Guid> TradeIds,
    decimal? FromPrice,
    string CurrencyCode,
    bool IsSaved,
    string CityName,
    string TimeZoneId,
    IReadOnlyList<ProfilePhoto> Photos,
    IReadOnlyList<PublicService> Services,
    IReadOnlyList<ProfileAvailabilityWindow> Availability,
    IReadOnlyList<PaymentMethod> PaymentMethods);
