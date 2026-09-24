using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;

namespace WorkHarbor.Identity.Application.Auth;

public interface IAuthCredentialRepository
{
    Task<AuthCredentialEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<AuthCredentialEntity?> FindByIdentityAsync(AuthProvider provider, string externalSubject, CancellationToken cancellationToken);

    void Add(AuthCredentialEntity credential);
}
