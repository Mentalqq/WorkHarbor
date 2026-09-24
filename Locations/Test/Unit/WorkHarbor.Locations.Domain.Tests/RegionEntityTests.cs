using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Domain.Exceptions;

namespace WorkHarbor.Locations.Domain.Tests;

public class RegionEntityTests
{
    private static readonly Guid CountryId = Guid.CreateVersion7();

    [Fact]
    public void Create_ValidInput_BelongsToTheCountryWithTrimmedName()
    {
        var region = RegionEntity.Create(CountryId, "  Cairo Governorate  ");

        Assert.Equal(CountryId, region.CountryId);
        Assert.Equal("Cairo Governorate", region.Name);
    }

    [Fact]
    public void Create_EmptyCountryId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => RegionEntity.Create(Guid.Empty, "Cairo Governorate"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankName_Throws(string? name)
    {
        Assert.Throws<DomainRuleViolationException>(() => RegionEntity.Create(CountryId, name));
    }

    [Fact]
    public void Create_NameOverLimit_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => RegionEntity.Create(CountryId, new string('x', RegionEntity.MaxNameLength + 1)));
    }
}
