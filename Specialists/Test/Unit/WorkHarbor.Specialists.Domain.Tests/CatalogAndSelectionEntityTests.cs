using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Tests;

public class CatalogAndSelectionEntityTests
{
    private static readonly Guid ProfileId = Guid.CreateVersion7();
    private static readonly Guid TradeId = Guid.CreateVersion7();
    private static readonly Guid CatalogServiceId = Guid.CreateVersion7();

    [Fact]
    public void TradeCreate_ValidInput_SetsFieldsAndTrimsTheName()
    {
        var trade = TradeEntity.Create("plumbing", " Plumbing ", 1, isEnabled: true);

        Assert.Equal("plumbing", trade.Key);
        Assert.Equal("Plumbing", trade.Name);
        Assert.Equal(1, trade.SortOrder);
        Assert.True(trade.IsEnabled);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Plumbing")]
    [InlineData("has space")]
    public void TradeCreate_InvalidKey_Throws(string? key)
    {
        Assert.Throws<DomainRuleViolationException>(() => TradeEntity.Create(key, "Name", 1, isEnabled: true));
    }

    [Fact]
    public void TradeCreate_BlankName_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => TradeEntity.Create("plumbing", "  ", 1, isEnabled: true));
    }

    [Fact]
    public void TradeUpdateDetails_NewValues_ReplacesNameAndOrderButNotTheKey()
    {
        var trade = TradeEntity.Create("plumbing", "Plumbing", 1, isEnabled: true);

        trade.UpdateDetails("Pipes", 4);

        Assert.Equal("Pipes", trade.Name);
        Assert.Equal(4, trade.SortOrder);
        Assert.Equal("plumbing", trade.Key);
    }

    [Fact]
    public void CatalogServiceCreate_KeyWithTradePrefix_IsAccepted()
    {
        var service = CatalogServiceEntity.Create(TradeId, "plumbing.kitchen-sink-installation", "Kitchen sink installation", 1, isEnabled: true);

        Assert.Equal(TradeId, service.TradeId);
        Assert.Equal("plumbing.kitchen-sink-installation", service.Key);
    }

    [Fact]
    public void CatalogServiceCreate_EmptyTradeId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => CatalogServiceEntity.Create(Guid.Empty, "plumbing.x", "X", 1, isEnabled: true));
    }

    [Fact]
    public void SpecialistTradeCreate_EmptyIds_Throw()
    {
        Assert.Throws<DomainRuleViolationException>(() => SpecialistTradeEntity.Create(Guid.Empty, TradeId));
        Assert.Throws<DomainRuleViolationException>(() => SpecialistTradeEntity.Create(ProfileId, Guid.Empty));
    }

    [Fact]
    public void SpecialistServiceCreate_ValidPrice_SetsFields()
    {
        var service = SpecialistServiceEntity.Create(ProfileId, CatalogServiceId, 150m);

        Assert.Equal(ProfileId, service.SpecialistProfileId);
        Assert.Equal(CatalogServiceId, service.CatalogServiceId);
        Assert.Equal(150m, service.Price);
    }

    [Theory]
    [InlineData("10.005", "10.01")]
    [InlineData("10.004", "10.00")]
    [InlineData("0.01", "0.01")]
    [InlineData("9999999.99", "9999999.99")]
    public void SpecialistServiceCreate_PriceWithinBounds_IsRoundedToTwoDecimals(string price, string expected)
    {
        var service = SpecialistServiceEntity.Create(ProfileId, CatalogServiceId, decimal.Parse(price, System.Globalization.CultureInfo.InvariantCulture));

        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), service.Price);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("0.004")]
    [InlineData("10000000")]
    [InlineData("9999999.995")]
    public void SpecialistServiceCreate_PriceOutOfBounds_Throws(string price)
    {
        Assert.Throws<DomainRuleViolationException>(() => SpecialistServiceEntity.Create(
            ProfileId, CatalogServiceId, decimal.Parse(price, System.Globalization.CultureInfo.InvariantCulture)));
    }

    [Fact]
    public void SpecialistServiceChangePrice_InvalidPrice_ThrowsAndKeepsTheOldPrice()
    {
        var service = SpecialistServiceEntity.Create(ProfileId, CatalogServiceId, 150m);

        Assert.Throws<DomainRuleViolationException>(() => service.ChangePrice(0m));

        Assert.Equal(150m, service.Price);
    }
}
