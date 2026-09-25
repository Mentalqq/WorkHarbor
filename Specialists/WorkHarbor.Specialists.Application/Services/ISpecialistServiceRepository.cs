using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Services;

public interface ISpecialistServiceRepository
{
    Task<IReadOnlyList<ProfileServiceItem>> ListByProfileAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    Task<SpecialistServiceEntity?> FindForUpdateAsync(Guid specialistProfileId, Guid serviceId, CancellationToken cancellationToken);

    void Add(SpecialistServiceEntity service);

    void Remove(SpecialistServiceEntity service);
}
