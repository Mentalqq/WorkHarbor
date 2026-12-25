using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace WorkHarbor.SharedKernel.Persistence;

public static class BaseEntityStamping
{
    // Run right before SaveChanges: it turns Deleted entries into soft deletes, so EF must not have acted on the state yet.
    public static void StampBaseEntities(this ChangeTracker changeTracker, DateTime now)
    {
        foreach (var entry in changeTracker.Entries<BaseEntity>().ToList())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Property(e => e.CreatedAt).CurrentValue = now;
                    break;

                case EntityState.Modified:
                    entry.Property(e => e.UpdatedAt).CurrentValue = now;
                    break;

                case EntityState.Deleted:
                    SoftDelete(entry, now);
                    break;

                case EntityState.Unchanged when HasChangedOwnedEntry(entry):
                    entry.Property(e => e.UpdatedAt).CurrentValue = now;
                    break;
            }
        }
    }

    // Owned rows share the owner's table: a change to them leaves the owner Unchanged yet still rewrites its row.
    private static bool HasChangedOwnedEntry(EntityEntry entry) =>
        entry.References.Any(reference => reference.TargetEntry is { } target
            && target.Metadata.IsOwned()
            && target.State is not EntityState.Unchanged and not EntityState.Detached);

    // Owned entries revert to Unchanged: cascadding their delete would null columns of a row that is only being flagged.
    private static void SoftDelete(EntityEntry<BaseEntity> entry, DateTime now)
    {
        foreach (var reference in entry.References)
        {
            if (reference.TargetEntry is { } target && target.Metadata.IsOwned() && target.State == EntityState.Deleted)
                target.State = EntityState.Unchanged;
        }

        entry.State = EntityState.Modified;
        entry.Property(e => e.DeletedAt).CurrentValue = now;
        entry.Property(e => e.UpdatedAt).CurrentValue = now;
    }
}
