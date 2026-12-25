using WorkHarbor.Locations.Domain.Geo;

namespace WorkHarbor.Locations.Application.Resolve;

// Bounding-box pre-filter only; the caller picks by great-circle distance.
public interface ICityCandidateRepository
{
    Task<IReadOnlyList<CityCandidate>> FindInBoxAsync(
        string countryCode, GeoBoundingBox box, CancellationToken cancellationToken);
}
