using WorkHarbor.SharedKernel;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class CatalogServiceEntity : BaseEntity
{
    private const string Label = "Service";

    public Guid TradeId { get; private set; }

    public string Key { get; private set; }

    public string Name { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsEnabled { get; private set; }

    private CatalogServiceEntity(Guid tradeId, string key, string name, int sortOrder, bool isEnabled)
    {
        TradeId = tradeId;
        Key = key;
        Name = name;
        SortOrder = sortOrder;
        IsEnabled = isEnabled;
    }

    public static CatalogServiceEntity Create(Guid tradeId, string? key, string? name, int sortOrder, bool isEnabled)
    {
        if (tradeId == Guid.Empty)
            throw new DomainRuleViolationException("A catalog service belongs to a trade.");

        return new CatalogServiceEntity(
            tradeId, CatalogValidation.ValidKey(key, Label), CatalogValidation.ValidName(name, Label), sortOrder, isEnabled);
    }

    public void UpdateDetails(string? name, int sortOrder)
    {
        Name = CatalogValidation.ValidName(name, Label);
        SortOrder = sortOrder;
    }
}
