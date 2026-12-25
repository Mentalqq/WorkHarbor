using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Specialists.Domain.Tests;

public class SpecialistProfileEntityTests
{
    private static readonly Guid UserId = Guid.CreateVersion7();
    private static readonly Guid CityId = Guid.CreateVersion7();

    [Fact]
    public void Create_ValidInput_SetsFieldsAndStartsAsVisibleDraftWithoutBio()
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, " Europe/Kyiv ");

        Assert.Equal(UserId, profile.UserId);
        Assert.Equal(CityId, profile.CityId);
        Assert.Equal("Europe/Kyiv", profile.TimeZoneId);
        Assert.Equal(SpecialistStatus.Draft, profile.Status);
        Assert.False(profile.IsHidden);
        Assert.Null(profile.Bio);
    }

    [Fact]
    public void Create_EmptyUserId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => SpecialistProfileEntity.Create(Guid.Empty, CityId, "Europe/Kyiv"));
    }

    [Fact]
    public void Create_EmptyCityId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => SpecialistProfileEntity.Create(UserId, Guid.Empty, "Europe/Kyiv"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankTimeZone_Throws(string? timeZoneId)
    {
        Assert.Throws<DomainRuleViolationException>(() => SpecialistProfileEntity.Create(UserId, CityId, timeZoneId));
    }

    [Fact]
    public void Create_TimeZoneOverLimit_Throws()
    {
        var tooLong = new string('x', SpecialistProfileEntity.MaxTimeZoneIdLength + 1);

        Assert.Throws<DomainRuleViolationException>(() => SpecialistProfileEntity.Create(UserId, CityId, tooLong));
    }

    [Fact]
    public void ChangeCity_ValidInput_UpdatesCityAndZoneAndKeepsTheRest()
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");
        var newCityId = Guid.CreateVersion7();

        profile.ChangeCity(newCityId, "Africa/Cairo");

        Assert.Equal(newCityId, profile.CityId);
        Assert.Equal("Africa/Cairo", profile.TimeZoneId);
        Assert.Equal(UserId, profile.UserId);
        Assert.Equal(SpecialistStatus.Draft, profile.Status);
    }

    [Fact]
    public void ChangeCity_EmptyCityId_ThrowsAndKeepsTheOldCity()
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");

        Assert.Throws<DomainRuleViolationException>(() => profile.ChangeCity(Guid.Empty, "Africa/Cairo"));

        Assert.Equal(CityId, profile.CityId);
        Assert.Equal("Europe/Kyiv", profile.TimeZoneId);
    }

    [Theory]
    [InlineData("abcde")]
    [InlineData("  abcde  ")]
    public void SetBio_AtTheMinimumLength_IsStoredTrimmed(string bio)
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");

        profile.SetBio(bio);

        Assert.Equal("abcde", profile.Bio);
    }

    [Fact]
    public void SetBio_AtTheMaximumLength_IsStored()
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");
        var bio = new string('x', SpecialistProfileEntity.MaxBioLength);

        profile.SetBio(bio);

        Assert.Equal(bio, profile.Bio);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("      ")]
    [InlineData("abcd")]
    [InlineData("  abcd  ")]
    public void SetBio_MissingOrTooShort_ThrowsAndKeepsTheOldBio(string? bio)
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");
        profile.SetBio("A valid bio");

        Assert.Throws<DomainRuleViolationException>(() => profile.SetBio(bio));

        Assert.Equal("A valid bio", profile.Bio);
    }

    [Fact]
    public void Publish_DraftProfile_BecomesLive()
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");

        profile.Publish(DateTime.UnixEpoch);

        Assert.Equal(SpecialistStatus.Live, profile.Status);
    }

    [Fact]
    public void Publish_AlreadyLiveHiddenProfile_StaysLiveAndHidden()
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");
        profile.Publish(DateTime.UnixEpoch);
        profile.SetHidden(true);

        profile.Publish(DateTime.UnixEpoch);

        Assert.Equal(SpecialistStatus.Live, profile.Status);
        Assert.True(profile.IsHidden);
    }

    [Fact]
    public void SetBio_OverTheMaximumLength_Throws()
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");

        Assert.Throws<DomainRuleViolationException>(
            () => profile.SetBio(new string('x', SpecialistProfileEntity.MaxBioLength + 1)));
    }

    [Fact]
    public void Publish_SecondTime_KeepsTheFirstPublishTime()
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");
        var first = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);

        profile.Publish(first);
        profile.SetHidden(true);
        profile.SetHidden(false);
        profile.Publish(first.AddDays(3));

        Assert.Equal(first, profile.PublishedAt);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void IsListed_OnlyWhenLiveAndVisible(bool isLive, bool isHidden, bool expected)
    {
        var profile = SpecialistProfileEntity.Create(UserId, CityId, "Europe/Kyiv");
        if (isLive)
            profile.Publish(DateTime.UnixEpoch);
        profile.SetHidden(isHidden);

        Assert.Equal(expected, profile.IsListed);
    }
}
