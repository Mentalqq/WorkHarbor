using WorkHarbor.Locations.Application.Countries;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Application.Resolve;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Domain.Geo;

namespace WorkHarbor.Locations.Application.Tests.Resolve;

public class ReverseGeocodeServiceTests
{
    private const double Latitude = 49.2328;
    private const double Longitude = 28.4681;

    private readonly IGeocoder _geocoder = Substitute.For<IGeocoder>();
    private readonly ICountryRepository _countries = Substitute.For<ICountryRepository>();
    private readonly ICityCandidateRepository _candidates = Substitute.For<ICityCandidateRepository>();
    private readonly ReverseGeocodeService _sut;

    public ReverseGeocodeServiceTests()
    {
        _countries.GetEnabledAsync(Arg.Any<CancellationToken>()).Returns(
        [
            CountryEntity.Create("UA", "Ukraine", "+380", "UAH", 48.3794, 31.1656, 5, isEnabled: true),
            CountryEntity.Create("EG", "Egypt", "+20", "EGP", 26.8206, 30.8025, 5, isEnabled: true),
        ]);
        _candidates.FindInBoxAsync(Arg.Any<string>(), Arg.Any<GeoBoundingBox>(), Arg.Any<CancellationToken>()).Returns([]);
        _sut = new ReverseGeocodeService(_geocoder, _countries, _candidates, new CityResolveOptions { MaxMatchDistanceKm = 25 });
    }

    private void GeocoderReturns(ReverseGeocodeResult? result) =>
        _geocoder.ReverseAsync(Latitude, Longitude, Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(result);

    private static ReverseGeocodeResult Place(
        string country = "UA",
        string? locality = "Vinnytsya",
        string? state = "Vinnytsia Oblast",
        string? road = "Vyacheslava Chornovola Street",
        string? houseNumber = "29",
        string? postalCode = "21050") =>
        new(country, locality, state, road, houseNumber, postalCode);

    [Fact]
    public async Task ResolveAsync_CityWithinRadius_ReturnsTheCanonicalCityAndRegion()
    {
        var city = new CityCandidate(Guid.CreateVersion7(), "Vinnytsia", "Vinnytsia Oblast", 49.2331, 28.4682);
        GeocoderReturns(Place());
        _candidates.FindInBoxAsync("UA", Arg.Any<GeoBoundingBox>(), Arg.Any<CancellationToken>()).Returns([city]);

        var result = await _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None);

        Assert.True(result.IsSupportedCountry);
        Assert.True(result.IsCityMatched);
        Assert.Equal(city.CityId, result.CityId);
        Assert.Equal("Vinnytsia", result.CityName);
        Assert.Equal("Vinnytsia Oblast", result.RegionName);
        Assert.NotNull(result.MatchDistanceKm);
        Assert.InRange(result.MatchDistanceKm.Value, 0.0, 0.5);
        Assert.Equal("Vyacheslava Chornovola Street, 29", result.Address);
        Assert.Equal("21050", result.PostalCode);
    }

    [Fact]
    public async Task ResolveAsync_MatchDistance_IsRoundedToOneDecimal()
    {
        var city = new CityCandidate(Guid.CreateVersion7(), "Vinnytsia", "Vinnytsia Oblast", 49.2600, 28.4681);
        GeocoderReturns(Place());
        _candidates.FindInBoxAsync("UA", Arg.Any<GeoBoundingBox>(), Arg.Any<CancellationToken>()).Returns([city]);

        var result = await _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None);

        Assert.NotNull(result.MatchDistanceKm);
        Assert.Equal(Math.Round(result.MatchDistanceKm.Value, 1), result.MatchDistanceKm.Value);
    }

    [Fact]
    public async Task ResolveAsync_NoCityWithinRadius_FallsBackToTheGeocoderLocality()
    {
        var farCity = new CityCandidate(Guid.CreateVersion7(), "Lviv", "Lviv Oblast", 49.8397, 24.0297);
        GeocoderReturns(Place(locality: "Small Village", state: "Vinnytsia Oblast"));
        _candidates.FindInBoxAsync("UA", Arg.Any<GeoBoundingBox>(), Arg.Any<CancellationToken>()).Returns([farCity]);

        var result = await _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None);

        Assert.True(result.IsSupportedCountry);
        Assert.False(result.IsCityMatched);
        Assert.Null(result.CityId);
        Assert.Equal("Small Village", result.CityName);
        Assert.Equal("Vinnytsia Oblast", result.RegionName);
        Assert.Null(result.MatchDistanceKm);
    }

    [Fact]
    public async Task ResolveAsync_NoCityAndNoLocality_ReturnsNullCityName()
    {
        GeocoderReturns(Place(locality: null, state: null));

        var result = await _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None);

        Assert.False(result.IsCityMatched);
        Assert.Null(result.CityName);
        Assert.Null(result.RegionName);
    }

    [Fact]
    public async Task ResolveAsync_CountryNotEnabled_ReturnsUnsupportedWithoutSearchingCities()
    {
        GeocoderReturns(Place(country: "PL", locality: "Krakow", state: "Lesser Poland"));

        var result = await _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None);

        Assert.Equal("PL", result.CountryCode);
        Assert.False(result.IsSupportedCountry);
        Assert.False(result.IsCityMatched);
        Assert.Null(result.CityId);
        Assert.Null(result.CityName);
        Assert.Null(result.RegionName);
        Assert.Null(result.MatchDistanceKm);
        Assert.Equal("Vyacheslava Chornovola Street, 29", result.Address);
        await _candidates.DidNotReceive().FindInBoxAsync(
            Arg.Any<string>(), Arg.Any<GeoBoundingBox>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ResolveAsync_SearchesOnlyTheGeocodedCountry()
    {
        var egyptianCity = new CityCandidate(Guid.CreateVersion7(), "Cairo", "Cairo Governorate", Latitude, Longitude);
        GeocoderReturns(Place(country: "EG"));
        _candidates.FindInBoxAsync("EG", Arg.Any<GeoBoundingBox>(), Arg.Any<CancellationToken>()).Returns([egyptianCity]);

        var result = await _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None);

        Assert.Equal("Cairo", result.CityName);
        await _candidates.DidNotReceive().FindInBoxAsync("UA", Arg.Any<GeoBoundingBox>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("Main Street", "5", "Main Street, 5")]
    [InlineData("Main Street", null, "Main Street")]
    [InlineData("Main Street", "  ", "Main Street")]
    [InlineData(" Main Street ", " 5 ", "Main Street, 5")]
    [InlineData(null, "5", null)]
    [InlineData("  ", "5", null)]
    public async Task ResolveAsync_Address_IsRoadPlusHouseNumberOrNullWithoutARoad(
        string? road, string? houseNumber, string? expected)
    {
        GeocoderReturns(Place(road: road, houseNumber: houseNumber));

        var result = await _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None);

        Assert.Equal(expected, result.Address);
    }

    [Fact]
    public async Task ResolveAsync_GeocoderHasNothing_ThrowsAddressNotFound()
    {
        GeocoderReturns(null);

        await Assert.ThrowsAsync<AddressNotFoundException>(
            () => _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_GeocoderUnavailable_PropagatesTheException()
    {
        _geocoder.ReverseAsync(Latitude, Longitude, Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns<ReverseGeocodeResult?>(_ => throw new GeocoderUnavailableException(new HttpRequestException()));

        await Assert.ThrowsAsync<GeocoderUnavailableException>(
            () => _sut.ResolveAsync(Latitude, Longitude, "en", CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_PassesTheLanguageToTheGeocoder()
    {
        GeocoderReturns(Place());

        await _sut.ResolveAsync(Latitude, Longitude, "ar", CancellationToken.None);

        await _geocoder.Received(1).ReverseAsync(Latitude, Longitude, "ar", Arg.Any<CancellationToken>());
    }
}
