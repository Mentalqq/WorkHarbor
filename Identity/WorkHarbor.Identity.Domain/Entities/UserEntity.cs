using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.Exceptions;
using WorkHarbor.Identity.Domain.ValueObjects;
using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Languages;

namespace WorkHarbor.Identity.Domain.Entities;

public sealed class UserEntity : BaseEntity
{
    public const int MaxFullNameLength = 100;
    public const int MaxExternalPhotoUrlLength = 1000;

    public Guid AuthCredentialId { get; private set; }

    public string? FullName { get; private set; }

    public Role? Role { get; private set; }

    public Location? Location { get; private set; }

    public string? Language { get; private set; }

    public Guid? PhotoFileId { get; private set; }

    public string? ExternalPhotoUrl { get; private set; }

    public bool IsRegistrationComplete => FullName is not null && Role is not null && Location is not null;

    private UserEntity(Guid authCredentialId)
    {
        AuthCredentialId = authCredentialId;
    }

    public static UserEntity Create(Guid authCredentialId, string? fullName)
    {
        if (authCredentialId == Guid.Empty)
            throw new DomainRuleViolationException("An account belongs to an auth credential.");

        var trimmed = string.IsNullOrWhiteSpace(fullName) ? null : fullName.Trim();

        return new UserEntity(authCredentialId)
        {
            // Provider-supplied data, not user input: truncate rather than reject a sign-in the provider already vouched for.
            FullName = trimmed is { Length: > MaxFullNameLength } ? trimmed[..MaxFullNameLength] : trimmed,
        };
    }

    public UserEntity CreateSiblingAccount() => Create(AuthCredentialId, FullName);

    public void SetFullName(string? fullName)
    {
        var trimmed = fullName?.Trim();
        if (string.IsNullOrEmpty(trimmed) || trimmed.Length > MaxFullNameLength)
            throw new DomainRuleViolationException($"Full name must be 1-{MaxFullNameLength} characters.");

        FullName = trimmed;
    }

    public void SetRole(Role role)
    {
        if (!Enum.IsDefined(role))
            throw new DomainRuleViolationException("Unknown role.");

        Role = role;
    }

    public void SetLocation(Location location)
    {
        ArgumentNullException.ThrowIfNull(location);
        Location = location;
    }

    public void SetPhoto(Guid fileId)
    {
        if (fileId == Guid.Empty)
            throw new DomainRuleViolationException("A photo is a stored file.");

        PhotoFileId = fileId;
    }

    public void ClearPhoto() => PhotoFileId = null;

    // Provider-supplied data: an unusable URL is dropped rather than rejecting a sign-in the provider already vouched for.
    public void SetExternalPhotoUrl(string? url)
    {
        var trimmed = url?.Trim();
        var usable = !string.IsNullOrEmpty(trimmed)
            && trimmed.Length <= MaxExternalPhotoUrlLength
            && Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            && uri.Scheme == Uri.UriSchemeHttps;

        ExternalPhotoUrl = usable ? trimmed : null;
    }

    public void SetLanguage(string? language)
    {
        var normalized = language?.Trim().ToLowerInvariant();
        if (!SupportedLanguages.IsSupported(normalized))
            throw new DomainRuleViolationException(
                $"Language must be one of: {string.Join(", ", SupportedLanguages.All)}.");

        Language = normalized;
    }
}
