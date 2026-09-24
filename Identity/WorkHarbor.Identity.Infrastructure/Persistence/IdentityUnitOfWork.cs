using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WorkHarbor.Identity.Application;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Infrastructure.Persistence.Configurations;

namespace WorkHarbor.Identity.Infrastructure.Persistence;

public sealed class IdentityUnitOfWork : IIdentityUnitOfWork
{
    // SQL Server duplicate-key errors: 2601 (unique index), 2627 (unique constraint).
    private static readonly int[] DuplicateKeyErrorNumbers = [2601, 2627];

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
        catch (DbUpdateException ex) when (IsDuplicateIdentity(ex))
        {
            _db.ChangeTracker.Clear();
            throw new DuplicateAuthCredentialException(ex);
        }
    }

    private static bool IsDuplicateIdentity(DbUpdateException exception) =>
        exception.InnerException is SqlException sql
        && DuplicateKeyErrorNumbers.Contains(sql.Number)
        && sql.Message.Contains(AuthCredentialEntityConfiguration.UniqueIdentityIndexName, StringComparison.Ordinal);
}
