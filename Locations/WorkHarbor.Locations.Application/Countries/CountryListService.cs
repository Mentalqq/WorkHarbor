namespace WorkHarbor.Locations.Application.Countries;

public sealed class CountryListService
{
    private readonly ICountryRepository _countries;

    public CountryListService(ICountryRepository countries)
    {
        _countries = countries;
    }

    public async Task<IReadOnlyList<CountrySummary>> ListEnabledAsync(CancellationToken cancellationToken)
    {
        var countries = await _countries.GetEnabledAsync(cancellationToken);
        return countries.Select(CountrySummary.From).ToList();
    }
}
