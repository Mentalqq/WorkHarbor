using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.Exceptions;
using WorkHarbor.Identity.Domain.ValueObjects;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Identity.Domain.Entities;

public sealed class AuthCredentialEntity : BaseEntity
{
    public AuthProvider Provider { get; private set; }

    // Phone: the E.164 number. Google/Apple: the provider's sub (an email can be reassigned, a sub cannot).
    public string ExternalSubject { get; private set; }

    public string? Email { get; private set; }

    public string? Phone { get; private set; }

    private AuthCredentialEntity(AuthProvider provider, string externalSubject, string? email, string? phone)
    {
        Provider = provider;
        ExternalSubject = externalSubject;
        Email = email;
        Phone = phone;
    }

    public static AuthCredentialEntity CreateFromPhone(string phone)
    {
        if (!PhoneNumberFormat.IsValid(phone))
            throw new DomainRuleViolationException("Phone must be in E.164 format.");

        return new AuthCredentialEntity(AuthProvider.Phone, phone, email: null, phone);
    }

    public static AuthCredentialEntity CreateFromExternal(AuthProvider provider, string subject, string? email)
    {
        if (provider == AuthProvider.Phone || !Enum.IsDefined(provider))
            throw new DomainRuleViolationException("External sign-in requires an external provider.");

        if (string.IsNullOrWhiteSpace(subject))
            throw new DomainRuleViolationException("External subject is required.");

        var trimmedEmail = string.IsNullOrWhiteSpace(email) ? null : email.Trim();

        return new AuthCredentialEntity(provider, subject, trimmedEmail, phone: null);
    }
}
