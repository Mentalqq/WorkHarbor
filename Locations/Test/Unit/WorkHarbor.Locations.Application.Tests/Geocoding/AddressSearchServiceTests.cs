using WorkHarbor.Locations.Application.Geocoding;

namespace WorkHarbor.Locations.Application.Tests.Geocoding;

public class AddressSearchServiceTests
{
    private readonly IGeocoder _geocoder = Substitute.For<IGeocoder>();
    private readonly AddressSearchService _sut;

    public AddressSearchServiceTests()
    {
        _sut = new AddressSearchService(_geocoder);
    }

    [Fact]
    public async Task SearchAsync_TrimsQueryAndUppercasesCountryBeforeCallingTheGeocoder()
    {
        _geocoder.SearchAsync("Chornovola 29", "ar", "UA", AddressSearchService.MaxResults, Arg.Any<CancellationToken>())
            .Returns([new GeocodeMatch("Chornovola 29, Vinnytsia", 49.23, 28.47)]);

        var results = await _sut.SearchAsync("  Chornovola 29 ", "ar", " ua ", CancellationToken.None);

        Assert.Single(results);
        Assert.Equal("Chornovola 29, Vinnytsia", results[0].Label);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task SearchAsync_BlankCountry_SearchesEverywhere(string? countryCode)
    {
        _geocoder.SearchAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Is<string?>(x => x == null), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns([]);

        await _sut.SearchAsync("Kyiv", "en", countryCode, CancellationToken.None);

        await _geocoder.Received(1).SearchAsync(
            Arg.Is<string>("Kyiv"), Arg.Is<string>("en"), Arg.Is<string?>(x => x == null), AddressSearchService.MaxResults, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SearchAsync_GeocoderReturnsMoreThanTheCap_TrimsToTheCap()
    {
        var many = Enumerable.Range(0, 9).Select(i => new GeocodeMatch($"Place {i}", 49 + i / 100.0, 28)).ToList();
        _geocoder.SearchAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string?>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(many);

        var results = await _sut.SearchAsync("Place", "en", null, CancellationToken.None);

        Assert.Equal(AddressSearchService.MaxResults, results.Count);
    }
}
