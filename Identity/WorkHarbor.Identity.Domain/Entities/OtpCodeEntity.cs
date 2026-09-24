using System.Security.Cryptography;
using System.Text;
using WorkHarbor.Identity.Domain.Exceptions;
using WorkHarbor.Identity.Domain.ValueObjects;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Identity.Domain.Entities;

public sealed class OtpCodeEntity : BaseEntity
{
    public const int MaxFailedAttempts = 5;

    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    public string Phone { get; private set; }

    public string Code { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public int Attempts { get; private set; }

    // Set both when a code is redeemed and when a newer request supersedes it.
    public DateTime? ConsumedAt { get; private set; }

    private OtpCodeEntity(string phone, string code, DateTime expiresAt)
    {
        Phone = phone;
        Code = code;
        ExpiresAt = expiresAt;
    }

    public static OtpCodeEntity Issue(string phone, string code, DateTime issuedAt)
    {
        if (!PhoneNumberFormat.IsValid(phone))
            throw new DomainRuleViolationException("Phone must be in E.164 format.");

        if (string.IsNullOrEmpty(code))
            throw new DomainRuleViolationException("Code is required.");

        return new OtpCodeEntity(phone, code, issuedAt + Lifetime);
    }

    // Plaintext codes, but still a timing-safe comparison - free, avoids a side channel on the guess.
    public bool Matches(string code) =>
        CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(code), Encoding.ASCII.GetBytes(Code));

    public bool IsUsable(DateTime now) =>
        ConsumedAt is null && now < ExpiresAt && Attempts < MaxFailedAttempts;

    public void RegisterFailedAttempt() => Attempts++;

    public void Consume(DateTime now)
    {
        if (!IsUsable(now))
            throw new DomainRuleViolationException("The code is no longer usable.");

        ConsumedAt = now;
    }

    public void Invalidate(DateTime now) => ConsumedAt ??= now;
}
