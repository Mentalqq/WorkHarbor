using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Api;

public sealed record PublicProfileResponse(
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
    IReadOnlyList<ProfilePhotoResponse> Photos,
    IReadOnlyList<PublicServiceResponse> Services,
    IReadOnlyList<AvailabilityWindowResponse> Availability,
    IReadOnlyList<string> PaymentMethods)
{
    public static PublicProfileResponse From(PublicProfile profile) =>
        new(
            profile.Id,
            profile.FullName,
            profile.PhotoFileId,
            profile.ExternalPhotoUrl,
            profile.BioSnippet,
            profile.Bio,
            profile.TradeIds,
            profile.FromPrice,
            profile.CurrencyCode,
            profile.IsSaved,
            profile.CityName,
            profile.TimeZoneId,
            profile.Photos.Select(ProfilePhotoResponse.From).ToList(),
            profile.Services.Select(PublicServiceResponse.From).ToList(),
            profile.Availability.Select(AvailabilityWindowResponse.From).ToList(),
            profile.PaymentMethods.Select(EnumWireFormat.ToWire).ToList());
}
