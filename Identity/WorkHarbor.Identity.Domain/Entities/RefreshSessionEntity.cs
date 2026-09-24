using System.Security.Cryptography;
using System.Text;
using WorkHarbor.Identity.Domain.Exceptions;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Identity.Domain.Entities;

// Soft delete (DeletedAt) means revoked; the row stays so a replayed token is still recognised.
public sealed class RefreshSessionEntity : BaseEntity
{
    public Guid UserId { get; private set; }

    public Guid AuthCredentialId { get; private set; }

    // Every token minted by rotating from one sign-in shares this id; reuse of a rotated token revokes the whole family.
    public Guid FamilyId { get; private set; }

    // SHA-256 hex of the token; the plaintext is never stored.
    public string TokenHash { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public DateTime? RotatedAt { get; private set; }

    public bool IsRevoked => DeletedAt is not null;

    public bool IsRotated => RotatedAt is not null;

    private RefreshSessionEntity(Guid userId, Guid authCredentialId, Guid familyId, string tokenHash, DateTime expiresAt)
    {
        UserId = userId;
        AuthCredentialId = authCredentialId;
        FamilyId = familyId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
    }

    public static RefreshSessionEntity Issue(Guid userId, Guid authCredentialId, Guid familyId, string token, DateTime expiresAt)
    {
        if (userId == Guid.Empty || authCredentialId == Guid.Empty || familyId == Guid.Empty)
            throw new DomainRuleViolationException("A session needs an account, an auth credential and a family.");

        if (string.IsNullOrEmpty(token))
            throw new DomainRuleViolationException("Token is required.");

        return new RefreshSessionEntity(userId, authCredentialId, familyId, HashToken(token), expiresAt);
    }

    public static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public bool IsExpired(DateTime now) => now >= ExpiresAt;

    public bool WasRotatedWithin(TimeSpan window, DateTime now) => RotatedAt is { } rotatedAt && now - rotatedAt < window;

    public void MarkRotated(DateTime now)
    {
        if (IsRotated || IsRevoked)
            throw new DomainRuleViolationException("The session was already rotated or revoked.");

        RotatedAt = now;
    }
}
