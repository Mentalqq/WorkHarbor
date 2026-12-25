using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Application.Profiles;

public sealed record SpecialistProfile(
    Guid Id,
    string? FullName,
    Guid CityId,
    string CityName,
    string CurrencyCode,
    string TimeZoneId,
    SpecialistStatus Status,
    bool IsHidden,
    string? Bio,
    IReadOnlyList<ProfilePhoto> Photos,
    IReadOnlyList<Guid> Trades,
    IReadOnlyList<ProfileServiceItem> Services,
    IReadOnlyList<ProfileAvailabilityWindow> Availability,
    IReadOnlyList<PaymentMethod> PaymentMethods,
    ProfileSteps Steps)
{
    public static SpecialistProfile From(
        SpecialistProfileEntity profile, LocationLookupResult city, ProfileContents contents, string? fullName) =>
        new(
            profile.Id,
            fullName,
            profile.CityId,
            city.CityName,
            city.CurrencyCode,
            profile.TimeZoneId,
            profile.Status,
            profile.IsHidden,
            profile.Bio,
            contents.Photos.Select(photo => new ProfilePhoto(photo.FileId, photo.Position)).ToList(),
            contents.TradeIds,
            contents.Services,
            contents.Windows
                .OrderBy(window => ((int)window.DayOfWeek + 6) % 7)
                .ThenBy(window => window.StartTime)
                .Select(window => new ProfileAvailabilityWindow(window.DayOfWeek, window.StartTime, window.EndTime))
                .ToList(),
            contents.PaymentMethods,
            new ProfileSteps(
                Name: fullName is not null,
                Description: profile.Bio is not null && contents.AccountHasPhoto,
                Services: contents.Services.Count > 0,
                Availability: contents.Windows.Count > 0,
                PayMethods: contents.PaymentMethods.Count > 0));
}
