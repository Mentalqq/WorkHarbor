using Microsoft.Extensions.Logging.Abstractions;
using WorkHarbor.Files.Contracts;
using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

public class SpecialistPhotoServiceTests
{
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly ISpecialistPhotoRepository _photos = Substitute.For<ISpecialistPhotoRepository>();
    private readonly ISpecialistsUnitOfWork _unitOfWork = Substitute.For<ISpecialistsUnitOfWork>();
    private readonly IFileStorage _files = Substitute.For<IFileStorage>();
    private readonly SpecialistPhotoService _sut;
    private readonly Guid _userId = Guid.CreateVersion7();
    private readonly SpecialistProfileEntity _profile;

    public SpecialistPhotoServiceTests()
    {
        var cityId = Guid.CreateVersion7();
        _profile = SpecialistProfileEntity.Create(_userId, cityId, "Europe/Kyiv");
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(_profile);
        _profiles.FindByUserIdForGuardedChangeAsync(_userId, Arg.Any<CancellationToken>()).Returns(_profile);
        _photos.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([]);

        var accounts = Substitute.For<IAccountLookup>();
        accounts.FindAsync(_userId, Arg.Any<CancellationToken>())
            .Returns(new AccountLookupResult(_userId, "Ann Lee", IsSpecialist: true, HasPhoto: true));
        var locations = Substitute.For<ILocationLookup>();
        locations.FindCityAsync(cityId, Arg.Any<CancellationToken>())
            .Returns(new LocationLookupResult(cityId, "Lviv", Guid.CreateVersion7(), "Lviv Oblast", Guid.CreateVersion7(), "Ukraine", "UA", "Europe/Kyiv", "UAH"));

        var trades = Substitute.For<ISpecialistTradeRepository>();
        trades.ListTradeIdsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        var services = Substitute.For<ISpecialistServiceRepository>();
        services.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);

        var windows = Substitute.For<IAvailabilityRepository>();
        windows.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        var methods = Substitute.For<IPaymentMethodRepository>();
        methods.ListMethodsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);

        var reader = new SpecialistProfileReader(_profiles, new ProfileContentsLoader(_photos, trades, services, windows, methods), accounts, locations);
        _sut = new SpecialistPhotoService(
            _profiles, _photos, _unitOfWork, _files, reader, NullLogger<SpecialistPhotoService>.Instance);
    }

    private SpecialistPhotoEntity[] GivenPhotos(int count)
    {
        var photos = Enumerable.Range(0, count)
            .Select(position => SpecialistPhotoEntity.Create(_profile.Id, Guid.CreateVersion7(), position))
            .ToArray();
        _photos.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns(photos);
        return photos;
    }

    [Fact]
    public async Task AddAsync_NewPhoto_LoadsTheProfileForAGuardedChange()
    {
        await _sut.AddAsync(_userId, Guid.CreateVersion7(), CancellationToken.None);

        await _profiles.Received(1).FindByUserIdForGuardedChangeAsync(_userId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_NewPhoto_MarksItAttachedBeforeSaving()
    {
        var fileId = Guid.CreateVersion7();

        await _sut.AddAsync(_userId, fileId, CancellationToken.None);

        Received.InOrder(() =>
        {
            _files.MarkAttachedAsync(FilePurpose.WorkPhoto, fileId, _userId, Arg.Any<CancellationToken>());
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task AddAsync_NewPhoto_IsPlacedAfterTheHighestExistingPosition()
    {
        var existing = GivenPhotos(2);
        SpecialistPhotoEntity? added = null;
        _photos.When(p => p.Add(Arg.Any<SpecialistPhotoEntity>())).Do(call => added = call.Arg<SpecialistPhotoEntity>());
        var fileId = Guid.CreateVersion7();

        await _sut.AddAsync(_userId, fileId, CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(fileId, added.FileId);
        Assert.Equal(existing.Max(p => p.Position) + 1, added.Position);
        Assert.Equal(_profile.Id, added.SpecialistProfileId);
    }

    [Fact]
    public async Task AddAsync_SixthPhoto_ThrowsConflictWithoutTouchingStorage()
    {
        GivenPhotos(SpecialistPhotoEntity.MaxWorkPhotos);

        await Assert.ThrowsAsync<PhotoLimitReachedException>(
            () => _sut.AddAsync(_userId, Guid.CreateVersion7(), CancellationToken.None));

        await _files.DidNotReceive().MarkAttachedAsync(Arg.Any<FilePurpose>(), Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_SamePhotoTwice_ThrowsConflictWithoutSaving()
    {
        var existing = GivenPhotos(1);

        await Assert.ThrowsAsync<PhotoAlreadyAttachedException>(
            () => _sut.AddAsync(_userId, existing[0].FileId, CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_StorageRejectsTheFile_ThrowsWithoutSaving()
    {
        var fileId = Guid.CreateVersion7();
        _files.MarkAttachedAsync(FilePurpose.WorkPhoto, fileId, _userId, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException()));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.AddAsync(_userId, fileId, CancellationToken.None));

        _photos.DidNotReceive().Add(Arg.Any<SpecialistPhotoEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddAsync_MissingProfile_ThrowsNotFound()
    {
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns((SpecialistProfileEntity?)null);
        _profiles.FindByUserIdForGuardedChangeAsync(_userId, Arg.Any<CancellationToken>()).Returns((SpecialistProfileEntity?)null);

        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.AddAsync(_userId, Guid.CreateVersion7(), CancellationToken.None));
    }

    [Fact]
    public async Task RemoveAsync_OwnPhoto_DeletesTheFileAfterSaving()
    {
        var photo = GivenPhoto();

        await _sut.RemoveAsync(_userId, photo.FileId, CancellationToken.None);

        _photos.Received(1).Remove(photo);
        Received.InOrder(() =>
        {
            _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>());
            _files.DeleteAsync(photo.FileId, _userId, Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task RemoveAsync_StorageDeleteFails_StillSucceeds()
    {
        var photo = GivenPhoto();
        _files.DeleteAsync(photo.FileId, _userId, Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidOperationException()));

        await _sut.RemoveAsync(_userId, photo.FileId, CancellationToken.None);

        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveAsync_FileNotOnThisProfile_ThrowsNotFoundWithoutDeleting()
    {
        await Assert.ThrowsAsync<SpecialistPhotoNotFoundException>(
            () => _sut.RemoveAsync(_userId, Guid.CreateVersion7(), CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        await _files.DidNotReceive().DeleteAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    private SpecialistPhotoEntity GivenPhoto()
    {
        var photo = SpecialistPhotoEntity.Create(_profile.Id, Guid.CreateVersion7(), 0);
        _photos.FindByFileForUpdateAsync(_profile.Id, photo.FileId, Arg.Any<CancellationToken>()).Returns(photo);
        return photo;
    }
}
