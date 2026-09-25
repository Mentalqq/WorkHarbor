using Microsoft.EntityFrameworkCore;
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

    // The tracker is cleared on failure: a rejected Added entity would make any later save in this scope throw again.
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _db.ChangeTracker.Clear();
            throw new ConcurrencyConflictException(ex);
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolationOn(AuthCredentialEntityConfiguration.UniqueIdentityIndexName))
        {
            _db.ChangeTracker.Clear();
            throw new DuplicateAuthCredentialException(ex);
        }
    }
}
