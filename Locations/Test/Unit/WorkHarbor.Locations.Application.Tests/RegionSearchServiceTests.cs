using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Tests;

public class RegionSearchServiceTests
{
    private readonly IRegionRepository _regions = Substitute.For<IRegionRepository>();
    private readonly RegionSearchService _sut;

    public RegionSearchServiceTests()
    {
        _sut = new RegionSearchService(_regions);
    }

    [Fact]
    public async Task SearchAsync_TrimsQueryAndUppercasesCountryCodeBeforeCallingTheRepository()
    {
        _regions.SearchAsync("EG", "cai", RegionSearchService.MaxResults, Arg.Any<CancellationToken>())
            .Returns([RegionEntity.Create(Guid.CreateVersion7(), "Cairo")]);

        var results = await _sut.SearchAsync(" eg ", " cai ", CancellationToken.None);

        Assert.Single(results);
        Assert.Equal("Cairo", results[0].Name);
    }

    [Fact]
    public async Task SearchAsync_NullQuery_PassesEmptyStringToTheRepository()
    {
        _regions.SearchAsync("EG", "", RegionSearchService.MaxResults, Arg.Any<CancellationToken>())
            .Returns([]);

        var results = await _sut.SearchAsync("EG", null, CancellationToken.None);

        Assert.Empty(results);
        await _regions.Received(1).SearchAsync("EG", "", RegionSearchService.MaxResults, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SearchAsync_UnknownCountry_ReturnsEmptyWithoutThrowing()
    {
        _regions.SearchAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns([]);

        var results = await _sut.SearchAsync("ZZ", "anything", CancellationToken.None);

        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_MapsEachRegionToASummary()
    {
        var region = RegionEntity.Create(Guid.CreateVersion7(), "Lviv Oblast");
        _regions.SearchAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns([region]);

        var results = await _sut.SearchAsync("UA", "lv", CancellationToken.None);

        Assert.Equal(region.Id, results[0].Id);
        Assert.Equal(region.Name, results[0].Name);
    }
}
