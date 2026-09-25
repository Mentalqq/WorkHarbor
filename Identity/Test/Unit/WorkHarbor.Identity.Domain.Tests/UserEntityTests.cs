using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.Exceptions;
using WorkHarbor.Identity.Domain.ValueObjects;

namespace WorkHarbor.Identity.Domain.Tests;

public class UserEntityTests
{
    private static readonly Guid AuthCredentialId = Guid.CreateVersion7();

    private static Location AnyLocation() => Location.Create("UA", "Lviv", null, "1 Main St", 49.84, 24.03, null, isAddressPrivate: true);

    private static UserEntity NewUser(string? fullName = null) => UserEntity.Create(AuthCredentialId, fullName);

    [Fact]
    public void Create_ValidInput_BelongsToTheAuthCredentialWithNoRoleOrLocation()
    {
        var user = NewUser(" Ann Lee ");

        Assert.Equal(AuthCredentialId, user.AuthCredentialId);
        Assert.Equal("Ann Lee", user.FullName);
        Assert.Null(user.Role);
        Assert.Null(user.Location);
    }

    [Fact]
    public void Create_EmptyAuthCredentialId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => UserEntity.Create(Guid.Empty, "Ann"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankName_StoresNull(string? fullName)
    {
        Assert.Null(NewUser(fullName).FullName);
    }

    [Fact]
    public void Create_NameLongerThanLimit_TruncatesInsteadOfRejecting()
    {
        var user = NewUser(new string('x', 150));

        Assert.NotNull(user.FullName);
        Assert.Equal(UserEntity.MaxFullNameLength, user.FullName.Length);
    }

    [Fact]
    public void CreateSiblingAccount_CopiesAuthCredentialAndNameButNotRoleOrLocation()
    {
        var original = NewUser("Ann");
        original.SetRole(Role.Specialist);
        original.SetLocation(AnyLocation());

        var sibling = original.CreateSiblingAccount();

        Assert.NotEqual(original.Id, sibling.Id);
        Assert.Equal(original.AuthCredentialId, sibling.AuthCredentialId);
        Assert.Equal("Ann", sibling.FullName);
        Assert.Null(sibling.Role);
        Assert.Null(sibling.Location);
        Assert.False(sibling.IsRegistrationComplete);
    }

    [Fact]
    public void CreateSiblingAccount_NoNameYet_CopiesNull()
    {
        Assert.Null(NewUser().CreateSiblingAccount().FullName);
    }

    [Fact]
    public void SetFullName_Padded_StoresTrimmed()
    {
        var user = NewUser();

        user.SetFullName("  Ann Lee  ");

        Assert.Equal("Ann Lee", user.FullName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SetFullName_Blank_Throws(string? fullName)
    {
        var user = NewUser();

        Assert.Throws<DomainRuleViolationException>(() => user.SetFullName(fullName));
    }

    [Fact]
    public void SetFullName_OverLimit_Throws()
    {
        var user = NewUser();

        Assert.Throws<DomainRuleViolationException>(() => user.SetFullName(new string('x', UserEntity.MaxFullNameLength + 1)));
    }

    [Fact]
    public void SetFullName_AtLimit_Succeeds()
    {
        var user = NewUser();

        user.SetFullName(new string('x', UserEntity.MaxFullNameLength));

        Assert.NotNull(user.FullName);
        Assert.Equal(UserEntity.MaxFullNameLength, user.FullName.Length);
    }

    [Fact]
    public void SetRole_UnknownValue_Throws()
    {
        var user = NewUser();

        Assert.Throws<DomainRuleViolationException>(() => user.SetRole((Role)42));
    }

    [Fact]
    public void IsRegistrationComplete_NewUser_IsFalse()
    {
        Assert.False(NewUser().IsRegistrationComplete);
    }

    [Fact]
    public void IsRegistrationComplete_MissingLocation_IsFalse()
    {
        var user = NewUser("Ann");
        user.SetRole(Role.Client);

        Assert.False(user.IsRegistrationComplete);
    }

    [Fact]
    public void IsRegistrationComplete_NameButNoRoleAndLocation_IsFalse()
    {
        Assert.False(NewUser("Ann").IsRegistrationComplete);
    }

    [Fact]
    public void IsRegistrationComplete_NameRoleAndLocationSet_IsTrue()
    {
        var user = NewUser("Ann");
        user.SetRole(Role.Specialist);
        user.SetLocation(AnyLocation());

        Assert.True(user.IsRegistrationComplete);
    }

    [Fact]
    public void Create_NewUser_HasNoLanguageYet()
    {
        Assert.Null(NewUser().Language);
    }

    [Theory]
    [InlineData("en", "en")]
    [InlineData("ar", "ar")]
    [InlineData(" AR ", "ar")]
    public void SetLanguage_SupportedCode_StoresItLowercase(string input, string expected)
    {
        var user = NewUser();

        user.SetLanguage(input);

        Assert.Equal(expected, user.Language);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("fr")]
    [InlineData("english")]
    public void SetLanguage_UnsupportedCode_ThrowsAndKeepsThePreviousValue(string? language)
    {
        var user = NewUser();
        user.SetLanguage("ar");

        Assert.Throws<DomainRuleViolationException>(() => user.SetLanguage(language));
        Assert.Equal("ar", user.Language);
    }

    [Fact]
    public void CreateSiblingAccount_DoesNotCopyTheLanguage()
    {
        var original = NewUser("Ann");
        original.SetLanguage("ar");

        Assert.Null(original.CreateSiblingAccount().Language);
    }

    [Fact]
    public void SetLocation_Twice_ReplacesTheFirst()
    {
        var user = NewUser();
        user.SetLocation(AnyLocation());

        user.SetLocation(Location.Create("PL", "Krakow", null, "2 Rynek", 50.06, 19.94, null, isAddressPrivate: false));

        Assert.NotNull(user.Location);
        Assert.Equal("Krakow", user.Location.City);
    }

    [Fact]
    public void SetExternalPhotoUrl_HttpsUrl_IsStoredTrimmed()
    {
        var user = NewUser();

        user.SetExternalPhotoUrl(" https://lh3.example.com/a.jpg ");

        Assert.Equal("https://lh3.example.com/a.jpg", user.ExternalPhotoUrl);
    }

    [Theory]
    [InlineData("http://example.com/a.jpg")]
    [InlineData("ftp://example.com/a.jpg")]
    [InlineData("javascript:alert(1)")]
    [InlineData("not a url")]
    [InlineData("/relative/a.jpg")]
    [InlineData("   ")]
    [InlineData(null)]
    public void SetExternalPhotoUrl_UnusableValue_DropsTheStoredUrlWithoutThrowing(string? url)
    {
        var user = NewUser();
        user.SetExternalPhotoUrl("https://example.com/old.jpg");

        user.SetExternalPhotoUrl(url);

        Assert.Null(user.ExternalPhotoUrl);
    }

    [Fact]
    public void SetExternalPhotoUrl_OverTheLimit_IsDropped()
    {
        var user = NewUser();
        var tooLong = "https://example.com/" + new string('a', UserEntity.MaxExternalPhotoUrlLength);

        user.SetExternalPhotoUrl(tooLong);

        Assert.Null(user.ExternalPhotoUrl);
    }

    [Fact]
    public void SetPhoto_ThenClearPhoto_SetsAndRemovesTheFileId()
    {
        var user = NewUser();
        var fileId = Guid.CreateVersion7();

        user.SetPhoto(fileId);
        Assert.Equal(fileId, user.PhotoFileId);

        user.ClearPhoto();
        Assert.Null(user.PhotoFileId);
    }

    [Fact]
    public void SetPhoto_EmptyFileId_Throws()
    {
        Assert.Throws<DomainRuleViolationException>(() => NewUser().SetPhoto(Guid.Empty));
    }
}
