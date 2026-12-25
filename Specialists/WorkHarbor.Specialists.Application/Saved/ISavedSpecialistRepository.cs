using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Saved;

public interface ISavedSpecialistRepository
{
    Task<bool> ExistsAsync(Guid userId, Guid specialistProfileId, CancellationToken cancellationToken);

    Task<SavedSpecialistEntity?> FindForUpdateAsync(Guid userId, Guid specialistProfileId, CancellationToken cancellationToken);

    void Add(SavedSpecialistEntity saved);

    void Remove(SavedSpecialistEntity saved);
}
