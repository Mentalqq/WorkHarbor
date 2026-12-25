using WorkHarbor.Locations.Contracts;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.Specialists.Application.Profiles;

namespace WorkHarbor.Specialists.Application.Search;

public sealed class SpecialistSearchService
{
    private readonly ISpecialistSearchQuery _query;
    private readonly ILocationLookup _locations;
    private readonly IClock _clock;
    private readonly SpecialistCardBuilder _cards;

    public SpecialistSearchService(
        ISpecialistSearchQuery query, ILocationLookup locations, IClock clock, SpecialistCardBuilder cards)
    {
        _query = query;
        _locations = locations;
        _clock = clock;
        _cards = cards;
    }

    public async Task<SpecialistCardPage> SearchAsync(
        Guid callerUserId, SpecialistSearchFilter filter, PageRequest page, CancellationToken cancellationToken)
    {
        var city = await _locations.FindCityAsync(filter.CityId, cancellationToken) ?? throw new CityNotFoundException();

        var openAt = filter.AvailableNow ? LocalNow(city.TimeZoneId) : null;
        var rows = await _query.SearchAsync(
            new SpecialistSearchCriteria(callerUserId, filter, openAt, page), cancellationToken);

        var currencies = new Dictionary<Guid, string> { [filter.CityId] = city.CurrencyCode };
        return await _cards.BuildAsync(rows, page, currencies, cancellationToken);
    }

    private LocalMoment LocalNow(string timeZoneId)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(_clock.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(timeZoneId));

        return new LocalMoment(local.DayOfWeek, TimeOnly.FromDateTime(local));
    }
}
