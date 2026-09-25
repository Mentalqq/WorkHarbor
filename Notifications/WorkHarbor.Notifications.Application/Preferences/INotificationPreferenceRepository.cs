using WorkHarbor.Notifications.Domain.Entities;

namespace WorkHarbor.Notifications.Application.Preferences;

public interface INotificationPreferenceRepository
{
    Task<IReadOnlyList<NotificationPreferenceEntity>> ListByUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationPreferenceEntity>> ListByUserForUpdateAsync(Guid userId, CancellationToken cancellationToken);

    void Add(NotificationPreferenceEntity preference);
}
