using Microsoft.EntityFrameworkCore;
using WorkHarbor.Notifications.Application;
using WorkHarbor.Notifications.Infrastructure.Persistence.Configurations;
using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.Notifications.Infrastructure.Persistence;

public sealed class NotificationsUnitOfWork : INotificationsUnitOfWork
{
    private readonly NotificationsModuleDbContext _db;

    public NotificationsUnitOfWork(NotificationsModuleDbContext db)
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
        catch (DbUpdateException ex) when (ex.IsUniqueViolationOn(NotificationPreferenceEntityConfiguration.UniqueCategoryIndexName))
        {
            _db.ChangeTracker.Clear();
            throw new ConcurrencyConflictException(ex);
        }
    }
}
