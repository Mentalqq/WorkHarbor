using WorkHarbor.Notifications.Domain.Entities;
using WorkHarbor.Notifications.Domain.Enums;
using WorkHarbor.Notifications.Domain.Exceptions;

namespace WorkHarbor.Notifications.Domain.Tests;

public class NotificationPreferenceEntityTests
{
    private static readonly Guid UserId = Guid.CreateVersion7();

    [Fact]
    public void Create_ValidInput_SetsFields()
    {
        var preference = NotificationPreferenceEntity.Create(UserId, NotificationCategory.Messages, pushEnabled: true, soundEnabled: false);

        Assert.Equal(UserId, preference.UserId);
        Assert.Equal(NotificationCategory.Messages, preference.Category);
        Assert.True(preference.PushEnabled);
        Assert.False(preference.SoundEnabled);
    }

    [Fact]
    public void Create_EmptyUserId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => NotificationPreferenceEntity.Create(Guid.Empty, NotificationCategory.Messages, false, false));
    }

    [Fact]
    public void Create_UndefinedCategory_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(
            () => NotificationPreferenceEntity.Create(UserId, (NotificationCategory)99, false, false));
    }

    [Fact]
    public void Set_NewFlags_ReplacesBothAndKeepsTheCategory()
    {
        var preference = NotificationPreferenceEntity.Create(UserId, NotificationCategory.Promotions, false, false);

        preference.Set(pushEnabled: true, soundEnabled: true);

        Assert.True(preference.PushEnabled);
        Assert.True(preference.SoundEnabled);
        Assert.Equal(NotificationCategory.Promotions, preference.Category);
    }

    [Fact]
    public void Category_StoredValues_AreFixed()
    {
        Assert.Equal(0, (int)NotificationCategory.NewJobRequests);
        Assert.Equal(1, (int)NotificationCategory.Messages);
        Assert.Equal(2, (int)NotificationCategory.BookingUpdates);
        Assert.Equal(3, (int)NotificationCategory.Promotions);
    }
}
