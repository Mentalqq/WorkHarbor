using Microsoft.EntityFrameworkCore;
using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.Notifications.Domain.Entities;

namespace WorkHarbor.Notifications.Infrastructure.Persistence.Repositories;

public sealed class NotificationPreferenceRepository : INotificationPreferenceRepository
{
    private readonly NotificationsModuleDbContext _db;

    public NotificationPreferenceRepository(NotificationsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<NotificationPreferenceEntity>> ListByUserAsync(
        Guid userId, CancellationToken cancellationToken) =>
        await _db.NotificationPreferences.AsNoTracking().Where(p => p.UserId == userId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<NotificationPreferenceEntity>> ListByUserForUpdateAsync(
        Guid userId, CancellationToken cancellationToken) =>
        await _db.NotificationPreferences.Where(p => p.UserId == userId).ToListAsync(cancellationToken);

    public void Add(NotificationPreferenceEntity preference) => _db.NotificationPreferences.Add(preference);
}
