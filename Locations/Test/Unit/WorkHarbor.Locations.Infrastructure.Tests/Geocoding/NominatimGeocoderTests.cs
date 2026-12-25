using System.Net;
using Microsoft.Extensions.Options;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Infrastructure.Geocoding;

namespace WorkHarbor.Locations.Infrastructure.Tests.Geocoding;

public class NominatimGeocoderTests
{
    private const string FullReverseJson = """
        {
          "place_id": 1,
          "lat": "49.2328",
          "lon": "28.4681",
          "address": {
            "house_number": "29",
            "road": "Vyacheslava Chornovola Street",
            "city": "Vinnytsia",
            "state": "Vinnytsia Oblast",
            "postcode": "21050",
            "country_code": "ua"
          }
        }
        """;

    private static NominatimGeocoder Create(StubHttpMessageHandler handler)
    {
        var options = Options.Create(new GeocodingOptions
        {
            BaseUrl = "https://nominatim.test",
            UserAgent = "WorkHarbor/test",
            MinIntervalMs = 0,
        });
        var client = new HttpClient(handler) { BaseAddress = new Uri("https://nominatim.test/") };

        return new NominatimGeocoder(client, new GeocodingThrottle(options, TimeProvider.System));
    }

    [Fact]
    public async Task ReverseAsync_FullAddress_MapsEveryPart()
    {
        var geocoder = Create(StubHttpMessageHandler.Json(FullReverseJson));

        var result = await geocoder.ReverseAsync(49.2328, 28.4681, "en", CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("UA", result.CountryCode);
        Assert.Equal("Vinnytsia", result.Locality);
        Assert.Equal("Vinnytsia Oblast", result.State);
        Assert.Equal("Vyacheslava Chornovola Street", result.Road);
        Assert.Equal("29", result.HouseNumber);
        Assert.Equal("21050", result.PostalCode);
    }

    [Fact]
    public async Task ReverseAsync_RequestsJsonV2WithAddressDetailsCoordinatesAndLanguageFallback()
    {
        var handler = StubHttpMessageHandler.Json(FullReverseJson);
        var geocoder = Create(handler);

        await geocoder.ReverseAsync(49.2328, 28.4681, "ar", CancellationToken.None);

        var uri = Assert.Single(handler.Requests);
        Assert.Equal("/reverse", uri.AbsolutePath);
        Assert.Contains("format=jsonv2", uri.Query);
        Assert.Contains("addressdetails=1", uri.Query);
        Assert.Contains("zoom=18", uri.Query);
        Assert.Contains("lat=49.2328", uri.Query);
        Assert.Contains("lon=28.4681", uri.Query);
        Assert.Equal("ar,en", System.Web.HttpUtility.ParseQueryString(uri.Query)["accept-language"]);
    }

    [Fact]
    public async Task ReverseAsync_EnglishRequest_SendsEnglishOnly()
    {
        var handler = StubHttpMessageHandler.Json(FullReverseJson);
        var geocoder = Create(handler);

        await geocoder.ReverseAsync(49.2328, 28.4681, "en", CancellationToken.None);

        Assert.Equal("en", System.Web.HttpUtility.ParseQueryString(handler.Requests[0].Query)["accept-language"]);
    }

    [Theory]
    [InlineData("""{"address":{"town":"Town","village":"Village","county":"County","country_code":"ua"}}""", "Town")]
    [InlineData("""{"address":{"village":"Village","municipality":"Muni","county":"County","country_code":"ua"}}""", "Village")]
    [InlineData("""{"address":{"municipality":"Muni","county":"County","country_code":"ua"}}""", "Muni")]
    [InlineData("""{"address":{"county":"County","country_code":"ua"}}""", "County")]
    [InlineData("""{"address":{"city":"  ","town":"Town","country_code":"ua"}}""", "Town")]
    public async Task ReverseAsync_Locality_IsTheFirstNonEmptyOfCityTownVillageMunicipalityCounty(string json, string expected)
    {
        var geocoder = Create(StubHttpMessageHandler.Json(json));

        var result = await geocoder.ReverseAsync(1, 1, "en", CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(expected, result.Locality);
    }

    [Fact]
    public async Task ReverseAsync_NoLocalityStateRoadOrPostcode_MapsThemToNull()
    {
        var geocoder = Create(StubHttpMessageHandler.Json("""{"address":{"country_code":"eg"}}"""));

        var result = await geocoder.ReverseAsync(1, 1, "en", CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("EG", result.CountryCode);
        Assert.Null(result.Locality);
        Assert.Null(result.State);
        Assert.Null(result.Road);
        Assert.Null(result.HouseNumber);
        Assert.Null(result.PostalCode);
    }

    [Fact]
    public async Task ReverseAsync_ErrorBody_ReturnsNull()
    {
        var geocoder = Create(StubHttpMessageHandler.Json("""{"error":"Unable to geocode"}"""));

        Assert.Null(await geocoder.ReverseAsync(0, 0, "en", CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_NoCountry_ReturnsNull()
    {
        var geocoder = Create(StubHttpMessageHandler.Json("""{"address":{"road":"Somewhere"}}"""));

        Assert.Null(await geocoder.ReverseAsync(0, 0, "en", CancellationToken.None));
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task ReverseAsync_ErrorStatus_ThrowsGeocoderUnavailable(HttpStatusCode status)
    {
        var geocoder = Create(StubHttpMessageHandler.Json("{}", status));

        await Assert.ThrowsAsync<GeocoderUnavailableException>(
            () => geocoder.ReverseAsync(1, 1, "en", CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_MalformedBody_ThrowsGeocoderUnavailable()
    {
        var geocoder = Create(StubHttpMessageHandler.Json("<html>not json</html>"));

        await Assert.ThrowsAsync<GeocoderUnavailableException>(
            () => geocoder.ReverseAsync(1, 1, "en", CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_ConnectionFailure_ThrowsGeocoderUnavailable()
    {
        var geocoder = Create(new StubHttpMessageHandler((_, _) => throw new HttpRequestException("down")));

        await Assert.ThrowsAsync<GeocoderUnavailableException>(
            () => geocoder.ReverseAsync(1, 1, "en", CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_ClientTimeout_ThrowsGeocoderUnavailable()
    {
        var geocoder = Create(new StubHttpMessageHandler((_, _) => throw new TaskCanceledException("timeout")));

        await Assert.ThrowsAsync<GeocoderUnavailableException>(
            () => geocoder.ReverseAsync(1, 1, "en", CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_CallerCancelled_PropagatesCancellationInsteadOfUnavailable()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var geocoder = Create(StubHttpMessageHandler.Json(FullReverseJson));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => geocoder.ReverseAsync(1, 1, "en", cts.Token));
    }

    [Fact]
    public async Task SearchAsync_ParsesLabelsAndInvariantCoordinatesAndSkipsUnusableItems()
    {
        var json = """
            [
              {"display_name":"Chornovola 29, Vinnytsia","lat":"49.2328","lon":"28.4681"},
              {"display_name":"Bad coordinates","lat":"abc","lon":"28.4"},
              {"display_name":"Out of range","lat":"95","lon":"28.4"},
              {"display_name":"   ","lat":"49.0","lon":"28.0"},
              {"lat":"49.0","lon":"28.0"}
            ]
            """;
        var geocoder = Create(StubHttpMessageHandler.Json(json));

        var results = await geocoder.SearchAsync("Chornovola 29", "en", null, 5, CancellationToken.None);

        var match = Assert.Single(results);
        Assert.Equal("Chornovola 29, Vinnytsia", match.Label);
        Assert.Equal(49.2328, match.Latitude);
        Assert.Equal(28.4681, match.Longitude);
    }

    [Fact]
    public async Task SearchAsync_RequestEscapesTheQueryAndRestrictsTheCountryInLowercase()
    {
        var handler = StubHttpMessageHandler.Json("[]");
        var geocoder = Create(handler);

        await geocoder.SearchAsync("a&b c", "ar", "UA", 5, CancellationToken.None);

        var query = System.Web.HttpUtility.ParseQueryString(handler.Requests[0].Query);
        Assert.Equal("/search", handler.Requests[0].AbsolutePath);
        Assert.Equal("a&b c", query["q"]);
        Assert.Equal("ar,en", query["accept-language"]);
        Assert.Equal("ua", query["countrycodes"]);
        Assert.Equal("5", query["limit"]);
        Assert.Equal("jsonv2", query["format"]);
    }

    [Fact]
    public async Task SearchAsync_NoCountry_OmitsTheCountryRestriction()
    {
        var handler = StubHttpMessageHandler.Json("[]");
        var geocoder = Create(handler);

        await geocoder.SearchAsync("Kyiv", "en", null, 5, CancellationToken.None);

        Assert.DoesNotContain("countrycodes", handler.Requests[0].Query);
    }

    [Fact]
    public async Task SearchAsync_ServerError_ThrowsGeocoderUnavailable()
    {
        var geocoder = Create(StubHttpMessageHandler.Json("[]", HttpStatusCode.BadGateway));

        await Assert.ThrowsAsync<GeocoderUnavailableException>(
            () => geocoder.SearchAsync("Kyiv", "en", null, 5, CancellationToken.None));
    }
}
