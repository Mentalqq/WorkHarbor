using WorkHarbor.SharedKernel;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class TradeEntity : BaseEntity
{
    private const string Label = "Trade";

    public string Key { get; private set; }

    public string Name { get; private set; }

    public int SortOrder { get; private set; }

    public bool IsEnabled { get; private set; }

    private TradeEntity(string key, string name, int sortOrder, bool isEnabled)
    {
        Key = key;
        Name = name;
        SortOrder = sortOrder;
        IsEnabled = isEnabled;
    }

    public static TradeEntity Create(string? key, string? name, int sortOrder, bool isEnabled) =>
        new(CatalogValidation.ValidKey(key, Label), CatalogValidation.ValidName(name, Label), sortOrder, isEnabled);

    public void UpdateDetails(string? name, int sortOrder)
    {
        Name = CatalogValidation.ValidName(name, Label);
        SortOrder = sortOrder;
    }
}
