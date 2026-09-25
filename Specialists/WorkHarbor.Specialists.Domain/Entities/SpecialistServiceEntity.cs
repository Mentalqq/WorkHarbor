using WorkHarbor.SharedKernel;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class SpecialistServiceEntity : BaseEntity
{
    public const int MaxPerProfile = 30;
    public const decimal MaxPrice = 9_999_999.99m;
    public const int PriceDecimals = 2;

    public Guid SpecialistProfileId { get; private set; }

    public Guid CatalogServiceId { get; private set; }

    public decimal Price { get; private set; }

    private SpecialistServiceEntity(Guid specialistProfileId, Guid catalogServiceId, decimal price)
    {
        SpecialistProfileId = specialistProfileId;
        CatalogServiceId = catalogServiceId;
        Price = price;
    }

    public static SpecialistServiceEntity Create(Guid specialistProfileId, Guid catalogServiceId, decimal price)
    {
        if (specialistProfileId == Guid.Empty)
            throw new DomainRuleViolationException("A service belongs to a specialist profile.");
        if (catalogServiceId == Guid.Empty)
            throw new DomainRuleViolationException("A service points at a catalog service.");

        return new SpecialistServiceEntity(specialistProfileId, catalogServiceId, ValidPrice(price));
    }

    public void ChangePrice(decimal price) => Price = ValidPrice(price);

    private static decimal ValidPrice(decimal price)
    {
        var rounded = Math.Round(price, PriceDecimals, MidpointRounding.AwayFromZero);
        if (rounded <= 0 || rounded > MaxPrice)
            throw new DomainRuleViolationException($"Price must be greater than 0 and at most {MaxPrice}.");

        return rounded;
    }
}
