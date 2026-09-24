using WorkHarbor.Locations.Domain.Exceptions;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Locations.Domain.Entities;

public sealed class RegionEntity : BaseEntity
{
    public const int MaxNameLength = 200;

    public Guid CountryId { get; private set; }

    public string Name { get; private set; }

    private RegionEntity(Guid countryId, string name)
    {
        CountryId = countryId;
        Name = name;
    }

    public static RegionEntity Create(Guid countryId, string? name)
    {
        if (countryId == Guid.Empty)
            throw new DomainRuleViolationException("A region belongs to a country.");

        var trimmedName = name?.Trim();
        if (string.IsNullOrEmpty(trimmedName))
            throw new DomainRuleViolationException("Region name is required.");
        if (trimmedName.Length > MaxNameLength)
            throw new DomainRuleViolationException($"Region name must be at most {MaxNameLength} characters.");

        return new RegionEntity(countryId, trimmedName);
    }
}
