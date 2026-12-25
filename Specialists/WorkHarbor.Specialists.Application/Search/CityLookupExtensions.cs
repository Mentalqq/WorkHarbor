using WorkHarbor.Locations.Contracts;

namespace WorkHarbor.Specialists.Application.Search;

internal static class CityLookupExtensions
{
    // Locations never hard-deletes a city, so a missing city of a stored profile is a data fault, not a client error.
    public static async Task<LocationLookupResult> GetProfileCityAsync(
        this ILocationLookup locations, Guid cityId, CancellationToken cancellationToken) =>
        await locations.FindCityAsync(cityId, cancellationToken)
            ?? throw new InvalidOperationException($"City {cityId} of a specialist profile no longer exists.");
}
