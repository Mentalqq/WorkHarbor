using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Availability;

public interface IAvailabilityRepository
{
    Task<IReadOnlyList<AvailabilityWindowEntity>> ListByProfileAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    Task<IReadOnlyList<AvailabilityWindowEntity>> ListForUpdateAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    void Add(AvailabilityWindowEntity window);

    void Remove(AvailabilityWindowEntity window);
}
