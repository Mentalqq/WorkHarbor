using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Identity.Application.Tests;

internal static class TestData
{
    public static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    public const string Phone = "+380501234567";

    public static AuthCredentialEntity PhoneCredential() => AuthCredentialEntity.CreateFromPhone(Phone);

    public static UserEntity AccountOf(AuthCredentialEntity credential, string? fullName = null) =>
        UserEntity.Create(credential.Id, fullName);

    public static RefreshSessionEntity SessionOf(UserEntity user, string token, Guid? familyId = null) =>
        RefreshSessionEntity.Issue(user.Id, user.AuthCredentialId, familyId ?? Guid.CreateVersion7(), token, Now.AddDays(365));

    // DeletedAt is stamped by the persistence layer only; a unit test has no store, so set it directly.
    public static void MarkRevoked(RefreshSessionEntity session)
    {
        var deletedAt = typeof(BaseEntity).GetProperty(nameof(BaseEntity.DeletedAt))
            ?? throw new InvalidOperationException("BaseEntity.DeletedAt is missing.");

        deletedAt.SetValue(session, Now);
    }
}
