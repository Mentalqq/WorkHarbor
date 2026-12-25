using System.Security.Cryptography;
using System.Text;
using WorkHarbor.SharedKernel.Exceptions;
using WorkHarbor.Identity.Domain.ValueObjects;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Identity.Domain.Entities;

public sealed class OtpCodeEntity : BaseEntity
{
    public const int MaxFailedAttempts = 5;

    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    public string Phone { get; private set; }

    public string CodeHash { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public int Attempts { get; private set; }

    // Set both when a code is redeemed and when a newer request supersedes it.
    public DateTime? ConsumedAt { get; private set; }

    public DateTime? RedeemedAt { get; private set; }

    private OtpCodeEntity(string phone, string codeHash, DateTime expiresAt)
    {
        Phone = phone;
        CodeHash = codeHash;
        ExpiresAt = expiresAt;
    }

    public static OtpCodeEntity Issue(string phone, string codeHash, DateTime issuedAt)
    {
        if (!PhoneNumberFormat.IsValid(phone))
            throw new DomainRuleViolationException("Phone must be in E.164 format.");

        if (string.IsNullOrEmpty(codeHash))
            throw new DomainRuleViolationException("Code hash is required.");

        return new OtpCodeEntity(phone, codeHash, issuedAt + Lifetime);
    }

    public bool Matches(string codeHash) =>
        CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(codeHash), Encoding.ASCII.GetBytes(CodeHash));

    public bool IsUsable(DateTime now) =>
        ConsumedAt is null && now < ExpiresAt && Attempts < MaxFailedAttempts;

    public void RegisterFailedAttempt() => Attempts++;

    public void Redeem(DateTime now)
    {
        if (!IsUsable(now))
            throw new DomainRuleViolationException("The code is no longer usable.");

        ConsumedAt = now;
        RedeemedAt = now;
    }

    public void Invalidate(DateTime now) => ConsumedAt ??= now;
}
