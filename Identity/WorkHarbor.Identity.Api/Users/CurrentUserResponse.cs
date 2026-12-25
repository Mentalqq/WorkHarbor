using WorkHarbor.Identity.Application.Users;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Identity.Api.Users;

public sealed record CurrentUserResponse(
    Guid Id,
    Guid AuthCredentialId,
    string Provider,
    string? FullName,
    string? Phone,
    string? Email,
    string? Role,
    LocationResponse? Location,
    string? Language,
    Guid? PhotoFileId,
    string? ExternalPhotoUrl,
    bool IsRegistrationComplete)
{
    public static CurrentUserResponse From(UserProfile profile) =>
        new(
            profile.Id,
            profile.AuthCredentialId,
            EnumWireFormat.ToWire(profile.Provider),
            profile.FullName,
            profile.Phone,
            profile.Email,
            profile.Role is { } role ? EnumWireFormat.ToWire(role) : null,
            profile.Location is null ? null : LocationResponse.From(profile.Location),
            profile.Language,
            profile.PhotoFileId,
            profile.ExternalPhotoUrl,
            profile.IsRegistrationComplete);
}
