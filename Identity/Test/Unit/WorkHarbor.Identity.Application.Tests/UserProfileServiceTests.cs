using Microsoft.Extensions.Logging.Abstractions;
using WorkHarbor.Files.Contracts;
using WorkHarbor.Identity.Application.Auth;
using WorkHarbor.Identity.Application.Users;
using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.Exceptions;

namespace WorkHarbor.Identity.Application.Tests;

public class UserProfileServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IAuthCredentialRepository _credentials = Substitute.For<IAuthCredentialRepository>();
    private readonly IIdentityUnitOfWork _unitOfWork = Substitute.For<IIdentityUnitOfWork>();
    private readonly IFileStorage _files = Substitute.For<IFileStorage>();
    private readonly UserProfileService _sut;
    private readonly AuthCredentialEntity _credential = AuthCredentialEntity.CreateFromPhone("+380501234567");
    private readonly UserEntity _user;

    public UserProfileServiceTests()
    {
        _user = UserEntity.Create(_credential.Id, null);
        _credentials.FindByIdAsync(_credential.Id, Arg.Any<CancellationToken>()).Returns(_credential);
        _users.FindByIdAsync(_user.Id, Arg.Any<CancellationToken>()).Returns(_user);
        _users.FindByIdForUpdateAsync(_user.Id, Arg.Any<CancellationToken>()).Returns(_user);
        _sut = new UserProfileService(_users, _credentials, _unitOfWork, _files, NullLogger<UserProfileService>.Instance);
    }

    [Fact]
    public async Task SetPhotoAsync_ValidFile_MarksItAttachedBeforeSavingAndReturnsIt()
    {
        var fileId = Guid.CreateVersion7();

        var profile = await _sut.SetPhotoAsync(_user.Id, fileId, CancellationToken.None);

        Assert.Equal(fileId, profile.PhotoFileId);
        Received.InOrder(() =>
        {
            _files.MarkAttachedAsync(FilePurpose.ProfilePhoto, fileId, _user.Id, Arg.Any<CancellationToken>());
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task SetPhotoAsync_FileIsAlreadyTheCurrentPhoto_ReturnsTheProfileWithoutTouchingStorageOrSaving()
    {
        var fileId = Guid.CreateVersion7();
        _user.SetPhoto(fileId);

        var profile = await _sut.SetPhotoAsync(_user.Id, fileId, CancellationToken.None);

        Assert.Equal(fileId, profile.PhotoFileId);
        await _files.DidNotReceive().MarkAttachedAsync(
            Arg.Any<FilePurpose>(), Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetPhotoAsync_FileRejectedByStorage_ThrowsWithoutSavingOrChangingThePhoto()
    {
        var fileId = Guid.CreateVersion7();
        _files.MarkAttachedAsync(FilePurpose.ProfilePhoto, fileId, _user.Id, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException()));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.SetPhotoAsync(_user.Id, fileId, CancellationToken.None));

        Assert.Null(_user.PhotoFileId);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetPhotoAsync_ReplacingAPhoto_DeletesThePreviousFileAfterSaving()
    {
        var previous = Guid.CreateVersion7();
        var replacement = Guid.CreateVersion7();
        _user.SetPhoto(previous);

        await _sut.SetPhotoAsync(_user.Id, replacement, CancellationToken.None);

        Received.InOrder(() =>
        {
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
            _files.DeleteAsync(previous, _user.Id, Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task SetPhotoAsync_PreviousFileDeleteFails_StillReturnsTheNewPhoto()
    {
        var replacement = Guid.CreateVersion7();
        _user.SetPhoto(Guid.CreateVersion7());
        _files.DeleteAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException()));

        var profile = await _sut.SetPhotoAsync(_user.Id, replacement, CancellationToken.None);

        Assert.Equal(replacement, profile.PhotoFileId);
    }

    [Fact]
    public async Task ClearPhotoAsync_ExistingPhoto_ClearsItSavesAndDeletesTheOldFile()
    {
        var previous = Guid.CreateVersion7();
        _user.SetPhoto(previous);

        var profile = await _sut.ClearPhotoAsync(_user.Id, CancellationToken.None);

        Assert.Null(profile.PhotoFileId);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _files.Received(1).DeleteAsync(previous, _user.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ClearPhotoAsync_NoPhoto_DeletesNothing()
    {
        await _sut.ClearPhotoAsync(_user.Id, CancellationToken.None);

        await _files.DidNotReceive().DeleteAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAsync_ExistingUser_MapsTheAccountAndItsAuthCredential()
    {
        var profile = await _sut.GetAsync(_user.Id, CancellationToken.None);

        Assert.Equal(_user.Id, profile.Id);
        Assert.Equal(_credential.Id, profile.AuthCredentialId);
        Assert.Equal(AuthProvider.Phone, profile.Provider);
        Assert.Equal("+380501234567", profile.Phone);
        Assert.False(profile.IsRegistrationComplete);
    }

    [Fact]
    public async Task GetAsync_UnknownUser_Throws()
    {
        await Assert.ThrowsAsync<UserNotFoundException>(() => _sut.GetAsync(Guid.CreateVersion7(), CancellationToken.None));
    }

    [Fact]
    public async Task SetFullNameAsync_ValidName_SavesAndReturnsTheTrimmedName()
    {
        var profile = await _sut.SetFullNameAsync(_user.Id, "  Ann Lee ", CancellationToken.None);

        Assert.Equal("Ann Lee", profile.FullName);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetFullNameAsync_BlankName_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(
            () => _sut.SetFullNameAsync(_user.Id, "  ", CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetRoleAsync_ValidRole_SavesAndReturnsIt()
    {
        var profile = await _sut.SetRoleAsync(_user.Id, Role.Specialist, CancellationToken.None);

        Assert.Equal(Role.Specialist, profile.Role);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetLocationAsync_ValidLocation_NormalisesSavesAndReturnsIt()
    {
        var profile = await _sut.SetLocationAsync(
            _user.Id, new UserLocation("ua", " Lviv ", null, " 1 Main St ", 49.84, 24.03, null, IsAddressPrivate: true), CancellationToken.None);

        Assert.Equal(new UserLocation("UA", "Lviv", null, "1 Main St", 49.84, 24.03, null, true), profile.Location);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetLocationAsync_InvalidCountry_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(() => _sut.SetLocationAsync(
            _user.Id, new UserLocation("UKR", "Lviv", null, "1 Main St", 49.84, 24.03, null, false), CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetLocationAsync_BlankAddress_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(() => _sut.SetLocationAsync(
            _user.Id, new UserLocation("UA", "Lviv", null, "  ", 49.84, 24.03, null, false), CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetLocationAsync_OutOfRangeCoordinates_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(() => _sut.SetLocationAsync(
            _user.Id, new UserLocation("UA", "Lviv", null, "1 Main St", 91, 24.03, null, false), CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetLocationAsync_OptionalParts_AreCarriedIntoTheProfile()
    {
        var profile = await _sut.SetLocationAsync(
            _user.Id,
            new UserLocation("UA", "Vinnytsia", " Vinnytsia Oblast ", "Chornovola 29", 49.2328, 28.4681, " 21050 ", true),
            CancellationToken.None);

        Assert.Equal(
            new UserLocation("UA", "Vinnytsia", "Vinnytsia Oblast", "Chornovola 29", 49.2328, 28.4681, "21050", true),
            profile.Location);
    }

    [Fact]
    public async Task GetAsync_NewUser_HasNoLanguage()
    {
        var profile = await _sut.GetAsync(_user.Id, CancellationToken.None);

        Assert.Null(profile.Language);
    }

    [Fact]
    public async Task SetLanguageAsync_SupportedLanguage_SavesAndReturnsIt()
    {
        var profile = await _sut.SetLanguageAsync(_user.Id, "ar", CancellationToken.None);

        Assert.Equal("ar", profile.Language);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetLanguageAsync_UnsupportedLanguage_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(
            () => _sut.SetLanguageAsync(_user.Id, "fr", CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetLanguageAsync_UnknownUser_Throws()
    {
        await Assert.ThrowsAsync<UserNotFoundException>(
            () => _sut.SetLanguageAsync(Guid.CreateVersion7(), "ar", CancellationToken.None));
    }

    [Fact]
    public async Task SetRoleAsync_UnknownUser_Throws()
    {
        await Assert.ThrowsAsync<UserNotFoundException>(
            () => _sut.SetRoleAsync(Guid.CreateVersion7(), Role.Client, CancellationToken.None));
    }

    [Fact]
    public async Task ProfileUpdates_AllThreeSteps_CompleteRegistration()
    {
        await _sut.SetFullNameAsync(_user.Id, "Ann", CancellationToken.None);
        await _sut.SetRoleAsync(_user.Id, Role.Client, CancellationToken.None);

        var profile = await _sut.SetLocationAsync(
            _user.Id, new UserLocation("UA", "Lviv", null, "1 Main St", 49.84, 24.03, null, true), CancellationToken.None);

        Assert.True(profile.IsRegistrationComplete);
    }
}
