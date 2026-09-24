using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Countries;

public interface ICountryRepository
{
    Task<IReadOnlyList<CountryEntity>> GetEnabledAsync(CancellationToken cancellationToken);
}
