using WorkHarbor.SharedKernel;
using WorkHarbor.Specialists.Domain.Enums;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class SpecialistProfileEntity : BaseEntity
{
    public const int MaxTimeZoneIdLength = 64;
    public const int MinBioLength = 5;
    public const int MaxBioLength = 1000;

    public Guid UserId { get; private set; }

    public Guid CityId { get; private set; }

    public string TimeZoneId { get; private set; }

    public SpecialistStatus Status { get; private set; }

    public bool IsHidden { get; private set; }

    public string? Bio { get; private set; }

    // First publish only; search orders by it.
    public DateTime? PublishedAt { get; private set; }

    public bool IsListed => Status == SpecialistStatus.Live && !IsHidden;

    private SpecialistProfileEntity(Guid userId, Guid cityId, string timeZoneId, SpecialistStatus status, bool isHidden)
    {
        UserId = userId;
        CityId = cityId;
        TimeZoneId = timeZoneId;
        Status = status;
        IsHidden = isHidden;
    }

    public static SpecialistProfileEntity Create(Guid userId, Guid cityId, string? timeZoneId)
    {
        if (userId == Guid.Empty)
            throw new DomainRuleViolationException("A specialist profile belongs to an account.");

        var validZoneId = ValidateCity(cityId, timeZoneId);

        return new SpecialistProfileEntity(userId, cityId, validZoneId, SpecialistStatus.Draft, isHidden: false);
    }

    public void ChangeCity(Guid cityId, string? timeZoneId)
    {
        var validZoneId = ValidateCity(cityId, timeZoneId);

        CityId = cityId;
        TimeZoneId = validZoneId;
    }

    public void SetBio(string? bio)
    {
        var trimmed = bio?.Trim();
        if (trimmed is null || trimmed.Length is < MinBioLength or > MaxBioLength)
            throw new DomainRuleViolationException($"Bio must be {MinBioLength}-{MaxBioLength} characters.");

        Bio = trimmed;
    }

    public void SetHidden(bool isHidden) => IsHidden = isHidden;

    public void Publish(DateTime publishedAt)
    {
        Status = SpecialistStatus.Live;
        PublishedAt ??= publishedAt;
    }

    private static string ValidateCity(Guid cityId, string? timeZoneId)
    {
        if (cityId == Guid.Empty)
            throw new DomainRuleViolationException("A specialist works in a city.");

        var trimmedZone = timeZoneId?.Trim();
        if (string.IsNullOrEmpty(trimmedZone))
            throw new DomainRuleViolationException("Time zone is required.");
        if (trimmedZone.Length > MaxTimeZoneIdLength)
            throw new DomainRuleViolationException($"Time zone must be at most {MaxTimeZoneIdLength} characters.");

        return trimmedZone;
    }
}
