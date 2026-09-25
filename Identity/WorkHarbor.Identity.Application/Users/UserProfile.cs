using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;

namespace WorkHarbor.Identity.Application.Users;

public sealed record UserProfile(
    Guid Id,
    Guid AuthCredentialId,
    AuthProvider Provider,
    string? FullName,
    string? Phone,
    string? Email,
    Role? Role,
    UserLocation? Location,
    string? Language,
    Guid? PhotoFileId,
    string? ExternalPhotoUrl,
    bool IsRegistrationComplete)
{
    public static UserProfile From(UserEntity user, AuthCredentialEntity credential) =>
        new(
            user.Id,
            credential.Id,
            credential.Provider,
            user.FullName,
            credential.Phone,
            credential.Email,
            user.Role,
            UserLocation.From(user.Location),
            user.Language,
            user.PhotoFileId,
            user.ExternalPhotoUrl,
            user.IsRegistrationComplete);
}
