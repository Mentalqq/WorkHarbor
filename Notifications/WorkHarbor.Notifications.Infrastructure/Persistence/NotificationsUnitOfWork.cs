using WorkHarbor.Notifications.Application;
using WorkHarbor.Notifications.Infrastructure.Persistence.Configurations;
using WorkHarbor.SharedKernel.Persistence;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Notifications.Infrastructure.Persistence;

public sealed class NotificationsUnitOfWork : INotificationsUnitOfWork
{
    private readonly NotificationsModuleDbContext _db;

    public NotificationsUnitOfWork(NotificationsModuleDbContext db)
    {
        _db = db;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _db.SaveChangesTranslatingConflictsAsync(
            cancellationToken,
            (NotificationPreferenceEntityConfiguration.UniqueCategoryIndexName, ex => new ConcurrencyConflictException(ex)));
}
