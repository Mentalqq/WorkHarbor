using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Profiles;

public interface ISpecialistProfileRepository
{
    Task<SpecialistProfileEntity?> FindByIdAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    Task<SpecialistProfileEntity?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<SpecialistProfileEntity?> FindByUserIdForUpdateAsync(Guid userId, CancellationToken cancellationToken);

    // Tracked and marked modified: the save updates the profile row under its xmin token, so concurrent changes to the profile's child rows conflict instead of racing past a count check.
    Task<SpecialistProfileEntity?> FindByUserIdForGuardedChangeAsync(Guid userId, CancellationToken cancellationToken);

    Task<bool> ExistsForUserAsync(Guid userId, CancellationToken cancellationToken);

    void Add(SpecialistProfileEntity profile);
}
