using WorkHarbor.Notifications.Domain.Enums;
using WorkHarbor.Notifications.Domain.Exceptions;
using WorkHarbor.SharedKernel;

namespace WorkHarbor.Notifications.Domain.Entities;

// A missing row means push and sound are both off, so nothing is stored until the user changes a setting.
public sealed class NotificationPreferenceEntity : BaseEntity
{
    public Guid UserId { get; private set; }

    public NotificationCategory Category { get; private set; }

    public bool PushEnabled { get; private set; }

    public bool SoundEnabled { get; private set; }

    private NotificationPreferenceEntity(Guid userId, NotificationCategory category, bool pushEnabled, bool soundEnabled)
    {
        UserId = userId;
        Category = category;
        PushEnabled = pushEnabled;
        SoundEnabled = soundEnabled;
    }

    public static NotificationPreferenceEntity Create(Guid userId, NotificationCategory category, bool pushEnabled, bool soundEnabled)
    {
        if (userId == Guid.Empty)
            throw new DomainRuleViolationException("A notification preference belongs to an account.");
        if (!Enum.IsDefined(category))
            throw new DomainRuleViolationException("Unknown notification category.");

        return new NotificationPreferenceEntity(userId, category, pushEnabled, soundEnabled);
    }

    public void Set(bool pushEnabled, bool soundEnabled)
    {
        PushEnabled = pushEnabled;
        SoundEnabled = soundEnabled;
    }
}
