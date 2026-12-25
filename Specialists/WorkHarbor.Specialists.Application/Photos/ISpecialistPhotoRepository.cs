using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Photos;

public interface ISpecialistPhotoRepository
{
    // Ordered by position.
    Task<IReadOnlyList<SpecialistPhotoEntity>> ListByProfileAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    Task<SpecialistPhotoEntity?> FindByFileForUpdateAsync(Guid specialistProfileId, Guid fileId, CancellationToken cancellationToken);

    void Add(SpecialistPhotoEntity photo);

    void Remove(SpecialistPhotoEntity photo);
}
