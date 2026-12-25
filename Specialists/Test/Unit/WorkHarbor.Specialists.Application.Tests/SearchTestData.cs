using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

internal static class SearchTestData
{
    public static LocationLookupResult City(Guid cityId, string timeZoneId, string currencyCode) =>
        new(cityId, "City", Guid.CreateVersion7(), "Region", Guid.CreateVersion7(), "Country", "UA", timeZoneId, currencyCode);

    public static SpecialistCardRow Row(Guid cityId, string? bio = "A short bio") =>
        new(Guid.CreateVersion7(), Guid.CreateVersion7(), cityId, bio, [], 100m, IsSaved: true);

    public static SpecialistProfileEntity LiveProfile()
    {
        var profile = SpecialistProfileEntity.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Europe/Kyiv");
        profile.Publish(DateTime.UnixEpoch);
        return profile;
    }
}
