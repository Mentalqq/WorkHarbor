using WorkHarbor.Identity.Application.Users;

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
    bool IsRegistrationComplete)
{
    public static CurrentUserResponse From(UserProfile profile) =>
        new(
            profile.Id,
            profile.AuthCredentialId,
            WireFormat.ToWire(profile.Provider),
            profile.FullName,
            profile.Phone,
            profile.Email,
            profile.Role is { } role ? WireFormat.ToWire(role) : null,
            profile.Location is null ? null : LocationResponse.From(profile.Location),
            profile.Language,
            profile.IsRegistrationComplete);
}
