using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.Notifications.Domain.Entities;
using WorkHarbor.Notifications.Domain.Enums;

namespace WorkHarbor.Notifications.Application.Tests;

public class NotificationPreferenceServiceTests
{
    private readonly INotificationPreferenceRepository _preferences = Substitute.For<INotificationPreferenceRepository>();
    private readonly INotificationsUnitOfWork _unitOfWork = Substitute.For<INotificationsUnitOfWork>();
    private readonly List<NotificationPreferenceEntity> _stored = [];
    private readonly NotificationPreferenceService _sut;
    private readonly Guid _userId = Guid.CreateVersion7();

    public NotificationPreferenceServiceTests()
    {
        _preferences.ListByUserAsync(_userId, Arg.Any<CancellationToken>()).Returns(_stored);
        _preferences.ListByUserForUpdateAsync(_userId, Arg.Any<CancellationToken>()).Returns(_stored);
        _preferences.When(p => p.Add(Arg.Any<NotificationPreferenceEntity>()))
            .Do(call => _stored.AddRange(call.Args().OfType<NotificationPreferenceEntity>()));
        _sut = new NotificationPreferenceService(_preferences, _unitOfWork);
    }

    private static CategoryPreference Change(NotificationCategory category, bool push, bool sound) => new(category, push, sound);

    [Fact]
    public async Task GetAsync_NewUser_ReportsAllFourCategoriesOffInOrder()
    {
        var result = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.Equal(
            [NotificationCategory.NewJobRequests, NotificationCategory.Messages, NotificationCategory.BookingUpdates, NotificationCategory.Promotions],
            result.Select(r => r.Category));
        Assert.All(result, r => Assert.False(r.Push || r.Sound));
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_CategoryWithoutARow_CreatesItAndSavesOnce()
    {
        var result = await _sut.SetAsync(_userId, [Change(NotificationCategory.Messages, true, false)], CancellationToken.None);

        var row = Assert.Single(_stored);
        Assert.Equal(NotificationCategory.Messages, row.Category);
        Assert.Equal(_userId, row.UserId);
        Assert.True(result.Single(r => r.Category == NotificationCategory.Messages).Push);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_CategoryWithARow_UpdatesItWithoutAddingAnother()
    {
        var existing = NotificationPreferenceEntity.Create(_userId, NotificationCategory.Messages, false, false);
        _stored.Add(existing);

        await _sut.SetAsync(_userId, [Change(NotificationCategory.Messages, true, true)], CancellationToken.None);

        Assert.True(existing.PushEnabled);
        Assert.True(existing.SoundEnabled);
        _preferences.DidNotReceive().Add(Arg.Any<NotificationPreferenceEntity>());
    }

    [Fact]
    public async Task SetAsync_Subset_LeavesTheOtherCategoriesUntouched()
    {
        var untouched = NotificationPreferenceEntity.Create(_userId, NotificationCategory.Promotions, true, true);
        _stored.Add(untouched);

        var result = await _sut.SetAsync(_userId, [Change(NotificationCategory.Messages, true, false)], CancellationToken.None);

        Assert.True(untouched.PushEnabled);
        Assert.True(untouched.SoundEnabled);
        Assert.True(result.Single(r => r.Category == NotificationCategory.Promotions).Sound);
        Assert.False(result.Single(r => r.Category == NotificationCategory.NewJobRequests).Push);
    }

    [Fact]
    public async Task SetAsync_DuplicateCategory_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<InvalidPreferencesException>(() => _sut.SetAsync(
            _userId,
            [Change(NotificationCategory.Messages, true, true), Change(NotificationCategory.Messages, false, false)],
            CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_UnknownCategory_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<InvalidPreferencesException>(
            () => _sut.SetAsync(_userId, [Change((NotificationCategory)99, true, true)], CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAsync_AnotherUsersRows_AreNotVisible()
    {
        var other = Guid.CreateVersion7();
        var otherRows = new List<NotificationPreferenceEntity>
        {
            NotificationPreferenceEntity.Create(other, NotificationCategory.Messages, true, true),
        };
        _preferences.ListByUserAsync(other, Arg.Any<CancellationToken>()).Returns(otherRows);

        var mine = await _sut.GetAsync(_userId, CancellationToken.None);
        var theirs = await _sut.GetAsync(other, CancellationToken.None);

        Assert.All(mine, r => Assert.False(r.Push));
        Assert.True(theirs.Single(r => r.Category == NotificationCategory.Messages).Push);
    }
}
