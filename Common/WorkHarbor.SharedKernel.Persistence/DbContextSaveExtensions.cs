using Microsoft.EntityFrameworkCore;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.SharedKernel.Persistence;

public static class DbContextSaveExtensions
{
    // The tracker is cleared on a translated failure: a rejected entity would make any later save in this scope throw again.
    public static async Task SaveChangesTranslatingConflictsAsync(
        this DbContext db,
        CancellationToken cancellationToken,
        params (string IndexName, Func<DbUpdateException, Exception> Translate)[] uniqueIndexes)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            db.ChangeTracker.Clear();
            throw new ConcurrencyConflictException(ex);
        }
        catch (DbUpdateException ex) when (uniqueIndexes.Any(index => ex.IsUniqueViolationOn(index.IndexName)))
        {
            db.ChangeTracker.Clear();
            throw uniqueIndexes.First(index => ex.IsUniqueViolationOn(index.IndexName)).Translate(ex);
        }
    }
}
