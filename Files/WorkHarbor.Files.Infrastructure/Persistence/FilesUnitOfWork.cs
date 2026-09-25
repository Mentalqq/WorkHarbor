using Microsoft.EntityFrameworkCore;
using WorkHarbor.Files.Application;

namespace WorkHarbor.Files.Infrastructure.Persistence;

public sealed class FilesUnitOfWork : IFilesUnitOfWork
{
    private readonly FilesModuleDbContext _db;

    public FilesUnitOfWork(FilesModuleDbContext db)
    {
        _db = db;
    }

    // The tracker is cleared on failure: a rejected entity would make any later save in this scope throw again.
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
    }
}
