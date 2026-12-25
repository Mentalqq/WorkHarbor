using WorkHarbor.Identity.Application;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Infrastructure.Persistence.Configurations;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Identity.Infrastructure.Persistence;

public sealed class IdentityUnitOfWork : IIdentityUnitOfWork
{
    private readonly IdentityModuleDbContext _db;

    public IdentityUnitOfWork(IdentityModuleDbContext db)
    {
        _db = db;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _db.SaveChangesTranslatingConflictsAsync(
            cancellationToken,
            (AuthCredentialEntityConfiguration.UniqueIdentityIndexName, ex => new DuplicateAuthCredentialException(ex)));
}
