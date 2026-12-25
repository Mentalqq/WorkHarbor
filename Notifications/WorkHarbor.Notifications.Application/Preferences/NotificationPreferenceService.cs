using WorkHarbor.Notifications.Domain.Entities;
using WorkHarbor.Notifications.Domain.Enums;

namespace WorkHarbor.Notifications.Application.Preferences;

public sealed class NotificationPreferenceService
{
    private readonly INotificationPreferenceRepository _preferences;
    private readonly INotificationsUnitOfWork _unitOfWork;

    public NotificationPreferenceService(INotificationPreferenceRepository preferences, INotificationsUnitOfWork unitOfWork)
    {
        _preferences = preferences;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CategoryPreference>> GetAsync(Guid userId, CancellationToken cancellationToken) =>
        AllCategories(await _preferences.ListByUserAsync(userId, cancellationToken));

    public async Task<IReadOnlyList<CategoryPreference>> SetAsync(
        Guid userId, IReadOnlyCollection<CategoryPreference> changes, CancellationToken cancellationToken)
    {
        if (!changes.All(change => Enum.IsDefined(change.Category)))
            throw new InvalidPreferencesException("Unknown notification category.");
        if (changes.Select(change => change.Category).Distinct().Count() != changes.Count)
            throw new InvalidPreferencesException("Notification categories must not repeat.");

        var stored = (await _preferences.ListByUserForUpdateAsync(userId, cancellationToken)).ToList();
        foreach (var change in changes)
        {
            var existing = stored.SingleOrDefault(preference => preference.Category == change.Category);
            if (existing is null)
            {
                var created = NotificationPreferenceEntity.Create(userId, change.Category, change.Push, change.Sound);
                _preferences.Add(created);
                stored.Add(created);
            }
            else
            {
                existing.Set(change.Push, change.Sound);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return AllCategories(stored);
    }

    private static IReadOnlyList<CategoryPreference> AllCategories(IReadOnlyCollection<NotificationPreferenceEntity> stored) =>
        Enum.GetValues<NotificationCategory>()
            .Select(category => stored.SingleOrDefault(preference => preference.Category == category) is { } preference
                ? new CategoryPreference(category, preference.PushEnabled, preference.SoundEnabled)
                : new CategoryPreference(category, Push: false, Sound: false))
            .ToList();
}
