using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorkHarbor.Locations.Application.Countries;
using WorkHarbor.Locations.Application.Geocoding;
using WorkHarbor.Locations.Application.Resolve;
using WorkHarbor.Locations.Application.Search;
using WorkHarbor.Locations.Application.Suggestions;
using WorkHarbor.SharedKernel.AspNetCore;
using WorkHarbor.SharedKernel.Languages;

namespace WorkHarbor.Locations.Api;

[ApiController]
[Authorize]
[Route("api/locations")]
public sealed class LocationsController : ControllerBase
{
    private readonly RegionSearchService _regions;
    private readonly CitySearchService _cities;
    private readonly CountryListService _countries;
    private readonly ReverseGeocodeService _reverse;
    private readonly AddressSearchService _addressSearch;
    private readonly CitySuggestionService _suggestions;

    public LocationsController(
        RegionSearchService regions,
        CitySearchService cities,
        CountryListService countries,
        ReverseGeocodeService reverse,
        AddressSearchService addressSearch,
        CitySuggestionService suggestions)
    {
        _regions = regions;
        _cities = cities;
        _countries = countries;
        _reverse = reverse;
        _addressSearch = addressSearch;
        _suggestions = suggestions;
    }

    // Phone sign-up needs the country list before the user has a session token.
    [HttpGet("countries")]
    [AllowAnonymous]
    public async Task<ActionResult<List<CountryResponse>>> ListCountries(CancellationToken cancellationToken)
    {
        var results = await _countries.ListEnabledAsync(cancellationToken);
        return results.Select(CountryResponse.From).ToList();
    }

    [HttpGet("regions")]
    public async Task<ActionResult<List<LocationResponse>>> SearchRegions(
        [FromQuery] RegionsQuery query, CancellationToken cancellationToken)
    {
        var results = await _regions.SearchAsync(query.CountryCode, query.Q, cancellationToken);
        return results.Select(LocationResponse.From).ToList();
    }

    [HttpGet("cities")]
    public async Task<ActionResult<List<LocationResponse>>> SearchCities(
        [FromQuery] CitiesQuery query, CancellationToken cancellationToken)
    {
        var results = await _cities.SearchAsync(query.RegionId, query.Q, cancellationToken);
        return results.Select(LocationResponse.From).ToList();
    }

    [HttpGet("reverse")]
    [EnableRateLimiting(LocationsRateLimitPolicies.Geocoding)]
    public async Task<ActionResult<ReverseResponse>> Reverse(
        [FromQuery] ReverseQuery query, CancellationToken cancellationToken)
    {
        // ValidationActionFilter has already rejected missing coordinates, so both have values here.
        var resolved = await _reverse.ResolveAsync(
            query.Latitude.GetValueOrDefault(),
            query.Longitude.GetValueOrDefault(),
            query.Language ?? SupportedLanguages.Default,
            cancellationToken);

        return ReverseResponse.From(resolved);
    }

    [HttpGet("search")]
    [EnableRateLimiting(LocationsRateLimitPolicies.Geocoding)]
    public async Task<ActionResult<List<AddressMatchResponse>>> SearchAddress(
        [FromQuery] AddressSearchQuery query, CancellationToken cancellationToken)
    {
        var matches = await _addressSearch.SearchAsync(
            query.Q, query.Language ?? SupportedLanguages.Default, query.CountryCode, cancellationToken);

        return matches.Select(AddressMatchResponse.From).ToList();
    }

    [HttpPost("city-suggestions")]
    public async Task<IActionResult> SuggestCity(CitySuggestionRequest request, CancellationToken cancellationToken)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        await _suggestions.SuggestAsync(
            userId,
            request.CountryCode,
            request.Name,
            request.Latitude.GetValueOrDefault(),
            request.Longitude.GetValueOrDefault(),
            cancellationToken);

        return NoContent();
    }
}
