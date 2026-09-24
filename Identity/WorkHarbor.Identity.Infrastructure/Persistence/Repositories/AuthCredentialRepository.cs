using Microsoft.EntityFrameworkCore;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;

namespace WorkHarbor.Identity.Infrastructure.Persistence.Repositories;

public sealed class AuthCredentialRepository : IAuthCredentialRepository
{
    private readonly IdentityModuleDbContext _db;

    public AuthCredentialRepository(IdentityModuleDbContext db)
    {
        _db = db;
    }

    public Task<AuthCredentialEntity?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _db.AuthCredentials.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<AuthCredentialEntity?> FindByIdentityAsync(
        AuthProvider provider, string externalSubject, CancellationToken cancellationToken) =>
        _db.AuthCredentials.AsNoTracking()
            .SingleOrDefaultAsync(c => c.Provider == provider && c.ExternalSubject == externalSubject, cancellationToken);

    public void Add(AuthCredentialEntity credential) => _db.AuthCredentials.Add(credential);
}
