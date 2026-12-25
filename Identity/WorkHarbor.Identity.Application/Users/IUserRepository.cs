using WorkHarbor.Identity.Domain.Entities;

namespace WorkHarbor.Identity.Application.Users;

public interface IUserRepository
{
    Task<UserEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<UserEntity?> FindByIdForUpdateAsync(Guid id, CancellationToken cancellationToken);

    Task<UserEntity?> FindOldestByAuthCredentialAsync(Guid authCredentialId, CancellationToken cancellationToken);

    Task<UserEntity?> FindOldestByAuthCredentialForUpdateAsync(Guid authCredentialId, CancellationToken cancellationToken);

    // Oldest first.
    Task<IReadOnlyList<UserEntity>> ListByAuthCredentialAsync(Guid authCredentialId, CancellationToken cancellationToken);

    Task<int> CountByAuthCredentialAsync(Guid authCredentialId, CancellationToken cancellationToken);

    void Add(UserEntity user);
}
