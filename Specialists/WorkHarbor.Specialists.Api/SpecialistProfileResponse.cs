using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Specialists.Application.Profiles;

namespace WorkHarbor.Specialists.Api;

public sealed record SpecialistProfileResponse(
    Guid Id,
    string? FullName,
    Guid CityId,
    string CityName,
    string CurrencyCode,
    string TimeZoneId,
    string Status,
    bool IsHidden,
    string? Bio,
    IReadOnlyList<ProfilePhotoResponse> Photos,
    IReadOnlyList<Guid> Trades,
    IReadOnlyList<ProfileServiceResponse> Services,
    IReadOnlyList<AvailabilityWindowResponse> Availability,
    IReadOnlyList<string> PaymentMethods,
    ProfileStepsResponse Steps)
{
    public static SpecialistProfileResponse From(SpecialistProfile profile) =>
        new(
            profile.Id,
            profile.FullName,
            profile.CityId,
            profile.CityName,
            profile.CurrencyCode,
            profile.TimeZoneId,
            EnumWireFormat.ToWire(profile.Status),
            profile.IsHidden,
            profile.Bio,
            profile.Photos.Select(ProfilePhotoResponse.From).ToList(),
            profile.Trades,
            profile.Services.Select(ProfileServiceResponse.From).ToList(),
            profile.Availability.Select(AvailabilityWindowResponse.From).ToList(),
            profile.PaymentMethods.Select(EnumWireFormat.ToWire).ToList(),
            ProfileStepsResponse.From(profile.Steps));
}
