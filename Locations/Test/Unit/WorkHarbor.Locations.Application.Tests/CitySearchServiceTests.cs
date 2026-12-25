using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Tests;

public class CitySearchServiceTests
{
    private readonly ICityRepository _cities = Substitute.For<ICityRepository>();
    private readonly CitySearchService _sut;
    private readonly Guid _regionId = Guid.CreateVersion7();

    public CitySearchServiceTests()
    {
        _sut = new CitySearchService(_cities);
    }

    [Fact]
    public async Task SearchAsync_TrimsQueryBeforeCallingTheRepository()
    {
        _cities.SearchAsync(_regionId, "lv", CitySearchService.MaxResults, Arg.Any<CancellationToken>())
            .Returns([CityEntity.Create(_regionId, "Lviv", "Europe/Kyiv", 49.84, 24.03)]);

        var results = await _sut.SearchAsync(_regionId, " lv ", CancellationToken.None);

        Assert.Single(results);
        Assert.Equal("Lviv", results[0].Name);
    }

    [Fact]
    public async Task SearchAsync_NullQuery_PassesEmptyStringToTheRepository()
    {
        _cities.SearchAsync(_regionId, "", CitySearchService.MaxResults, Arg.Any<CancellationToken>())
            .Returns([]);

        var results = await _sut.SearchAsync(_regionId, null, CancellationToken.None);

        Assert.Empty(results);
        await _cities.Received(1).SearchAsync(_regionId, "", CitySearchService.MaxResults, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SearchAsync_UnknownRegion_ReturnsEmptyWithoutThrowing()
    {
        _cities.SearchAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns([]);

        var results = await _sut.SearchAsync(Guid.CreateVersion7(), "anything", CancellationToken.None);

        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_MapsEachCityToASummary()
    {
        var city = CityEntity.Create(_regionId, "Kyiv", "Europe/Kyiv", 49.84, 24.03);
        _cities.SearchAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns([city]);

        var results = await _sut.SearchAsync(_regionId, "ky", CancellationToken.None);

        Assert.Equal(city.Id, results[0].Id);
        Assert.Equal(city.Name, results[0].Name);
    }
}
