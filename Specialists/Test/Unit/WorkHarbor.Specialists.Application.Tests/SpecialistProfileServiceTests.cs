using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;
using WorkHarbor.SharedKernel.Exceptions;
using WorkHarbor.SharedKernel.Time;

namespace WorkHarbor.Specialists.Application.Tests;

public class SpecialistProfileServiceTests
{
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly ISpecialistPhotoRepository _photos = Substitute.For<ISpecialistPhotoRepository>();
    private readonly ISpecialistTradeRepository _trades = Substitute.For<ISpecialistTradeRepository>();
    private readonly ISpecialistServiceRepository _services = Substitute.For<ISpecialistServiceRepository>();
    private readonly IAvailabilityRepository _windows = ProfileServiceTestFactory.EmptyWindows();
    private readonly IPaymentMethodRepository _methods = ProfileServiceTestFactory.EmptyMethods();
    private readonly ISpecialistsUnitOfWork _unitOfWork = Substitute.For<ISpecialistsUnitOfWork>();
    private readonly IAccountLookup _accounts = Substitute.For<IAccountLookup>();
    private readonly ILocationLookup _locations = Substitute.For<ILocationLookup>();
    private readonly SpecialistProfileService _sut;
    private readonly Guid _userId = Guid.CreateVersion7();
    private readonly LocationLookupResult _lviv = City("Lviv", "Europe/Kyiv");
    private readonly LocationLookupResult _cairo = City("Cairo", "Africa/Cairo");

    public SpecialistProfileServiceTests()
    {
        _accounts.FindAsync(_userId, Arg.Any<CancellationToken>())
            .Returns(new AccountLookupResult(_userId, "Ann Lee", IsSpecialist: true, HasPhoto: false));
        _locations.FindCityAsync(_lviv.CityId, Arg.Any<CancellationToken>()).Returns(_lviv);
        _locations.FindCityAsync(_cairo.CityId, Arg.Any<CancellationToken>()).Returns(_cairo);
        _photos.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        _trades.ListTradeIdsAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        _services.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        var reader = new SpecialistProfileReader(
            _profiles, new ProfileContentsLoader(_photos, _trades, _services, _windows, _methods), _accounts, _locations);
        _sut = new SpecialistProfileService(_profiles, _unitOfWork, _accounts, _locations, reader, Substitute.For<IClock>());
    }

    [Fact]
    public async Task SetBioAsync_ValidBio_SavesTheTrimmedBio()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdForUpdateAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        var profile = await _sut.SetBioAsync(_userId, "  Twenty years of plumbing.  ", CancellationToken.None);

        Assert.Equal("Twenty years of plumbing.", entity.Bio);
        Assert.Equal("Twenty years of plumbing.", profile.Bio);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetBioAsync_MissingProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.SetBioAsync(_userId, "Twenty years of plumbing.", CancellationToken.None));
    }

    [Fact]
    public async Task SetBioAsync_TooShortBio_ThrowsWithoutSaving()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdForUpdateAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        await Assert.ThrowsAsync<DomainRuleViolationException>(() => _sut.SetBioAsync(_userId, "abcd", CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("Twenty years of plumbing.", true, true)]
    [InlineData("Twenty years of plumbing.", false, false)]
    [InlineData(null, true, false)]
    public async Task GetAsync_BioAndAccountPhoto_DescriptionStepNeedsBoth(string? bio, bool accountHasPhoto, bool expected)
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        if (bio is not null)
            entity.SetBio(bio);
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);
        _accounts.FindAsync(_userId, Arg.Any<CancellationToken>())
            .Returns(new AccountLookupResult(_userId, "Ann Lee", IsSpecialist: true, HasPhoto: accountHasPhoto));

        var profile = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.Equal(expected, profile.Steps.Description);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SetVisibilityAsync_ExistingProfile_StoresTheFlagAndSaves(bool isHidden)
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        entity.SetHidden(!isHidden);
        _profiles.FindByUserIdForUpdateAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        var profile = await _sut.SetVisibilityAsync(_userId, isHidden, CancellationToken.None);

        Assert.Equal(isHidden, entity.IsHidden);
        Assert.Equal(isHidden, profile.IsHidden);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetVisibilityAsync_MissingProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.SetVisibilityAsync(_userId, true, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_WindowsAndPaymentMethods_CompleteTheirStepsAndListWindowsMondayFirst()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);
        _windows.ListByProfileAsync(entity.Id, Arg.Any<CancellationToken>()).Returns(
        [
            AvailabilityWindowEntity.Create(entity.Id, DayOfWeek.Sunday, new TimeOnly(9, 0), new TimeOnly(10, 0)),
            AvailabilityWindowEntity.Create(entity.Id, DayOfWeek.Monday, new TimeOnly(14, 0), new TimeOnly(18, 0)),
            AvailabilityWindowEntity.Create(entity.Id, DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(12, 0)),
        ]);
        _methods.ListMethodsAsync(entity.Id, Arg.Any<CancellationToken>()).Returns([PaymentMethod.Cash]);

        var profile = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.True(profile.Steps.Availability);
        Assert.True(profile.Steps.PayMethods);
        Assert.Equal(
            [(DayOfWeek.Monday, 8), (DayOfWeek.Monday, 14), (DayOfWeek.Sunday, 9)],
            profile.Availability.Select(w => (w.DayOfWeek, w.Start.Hour)));
        Assert.Equal([PaymentMethod.Cash], profile.PaymentMethods);
    }

    private SpecialistProfileEntity GivenProfileWith(bool bio, bool accountPhoto, bool service, bool paymentMethod)
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        if (bio)
            entity.SetBio("Twenty years of plumbing.");
        _profiles.FindByUserIdForUpdateAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);
        _accounts.FindAsync(_userId, Arg.Any<CancellationToken>())
            .Returns(new AccountLookupResult(_userId, "Ann Lee", IsSpecialist: true, HasPhoto: accountPhoto));
        if (service)
            _services.ListByProfileAsync(entity.Id, Arg.Any<CancellationToken>())
                .Returns([new ProfileServiceItem(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), 100m)]);
        if (paymentMethod)
            _methods.ListMethodsAsync(entity.Id, Arg.Any<CancellationToken>()).Returns([PaymentMethod.Cash]);
        return entity;
    }

    [Fact]
    public async Task PublishAsync_DescriptionServicesAndPaymentMethodsDone_GoesLiveWithoutAvailability()
    {
        var entity = GivenProfileWith(bio: true, accountPhoto: true, service: true, paymentMethod: true);

        var profile = await _sut.PublishAsync(_userId, CancellationToken.None);

        Assert.Equal(SpecialistStatus.Live, entity.Status);
        Assert.Equal(SpecialistStatus.Live, profile.Status);
        Assert.False(profile.Steps.Availability);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PublishAsync_NothingDone_ThrowsListingEveryMissingStepWithoutSaving()
    {
        var entity = GivenProfileWith(bio: false, accountPhoto: false, service: false, paymentMethod: false);

        var exception = await Assert.ThrowsAsync<ProfileIncompleteException>(
            () => _sut.PublishAsync(_userId, CancellationToken.None));

        Assert.Equal(["description", "services", "payMethods"], exception.MissingSteps);
        Assert.Equal(SpecialistStatus.Draft, entity.Status);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PublishAsync_BioSavedButAccountHasNoPhoto_DescriptionIsMissing()
    {
        GivenProfileWith(bio: true, accountPhoto: false, service: true, paymentMethod: true);

        var exception = await Assert.ThrowsAsync<ProfileIncompleteException>(
            () => _sut.PublishAsync(_userId, CancellationToken.None));

        Assert.Equal(["description"], exception.MissingSteps);
    }

    [Fact]
    public async Task PublishAsync_AccountWithoutAName_NameIsMissingAndNothingIsSaved()
    {
        GivenProfileWith(bio: true, accountPhoto: true, service: true, paymentMethod: true);
        _accounts.FindAsync(_userId, Arg.Any<CancellationToken>())
            .Returns(new AccountLookupResult(_userId, FullName: null, IsSpecialist: true, HasPhoto: true));

        var exception = await Assert.ThrowsAsync<ProfileIncompleteException>(
            () => _sut.PublishAsync(_userId, CancellationToken.None));

        Assert.Equal(["name"], exception.MissingSteps);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PublishAsync_HiddenLiveProfile_StaysLiveAndHidden()
    {
        var entity = GivenProfileWith(bio: true, accountPhoto: true, service: true, paymentMethod: true);
        entity.Publish(DateTime.UnixEpoch);
        entity.SetHidden(true);

        var profile = await _sut.PublishAsync(_userId, CancellationToken.None);

        Assert.Equal(SpecialistStatus.Live, profile.Status);
        Assert.True(profile.IsHidden);
    }

    [Fact]
    public async Task PublishAsync_MissingProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.PublishAsync(_userId, CancellationToken.None));
    }

    [Fact]
    public async Task GetAsync_ExistingProfile_CarriesTheAccountFullName()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        var profile = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.Equal("Ann Lee", profile.FullName);
    }

    [Fact]
    public async Task GetAsync_NoWindowsOrPaymentMethods_TheirStepsAreIncomplete()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        var profile = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.False(profile.Steps.Availability);
        Assert.False(profile.Steps.PayMethods);
    }

    [Fact]
    public async Task GetAsync_ProfileWithoutServices_ServicesStepIsIncomplete()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        var profile = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.False(profile.Steps.Services);
    }

    [Fact]
    public async Task GetAsync_ProfileWithAService_ServicesStepIsCompleteAndCurrencyComesFromTheCity()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);
        var tradeId = Guid.CreateVersion7();
        _trades.ListTradeIdsAsync(entity.Id, Arg.Any<CancellationToken>()).Returns([tradeId]);
        _services.ListByProfileAsync(entity.Id, Arg.Any<CancellationToken>())
            .Returns([new ProfileServiceItem(Guid.CreateVersion7(), Guid.CreateVersion7(), tradeId, 150m)]);

        var profile = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.True(profile.Steps.Services);
        Assert.Equal([tradeId], profile.Trades);
        Assert.Equal("UAH", profile.CurrencyCode);
    }

    [Fact]
    public async Task GetAsync_ProfileWithPhotos_ListsThemInPositionOrder()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);
        var first = SpecialistPhotoEntity.Create(entity.Id, Guid.CreateVersion7(), 0);
        var second = SpecialistPhotoEntity.Create(entity.Id, Guid.CreateVersion7(), 1);
        _photos.ListByProfileAsync(entity.Id, Arg.Any<CancellationToken>()).Returns([first, second]);

        var profile = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.Equal([first.FileId, second.FileId], profile.Photos.Select(p => p.FileId));
    }

    [Fact]
    public async Task CreateAsync_SpecialistAccount_StoresDraftProfileWithTheLookedUpZone()
    {
        SpecialistProfileEntity? added = null;
        _profiles.When(p => p.Add(Arg.Any<SpecialistProfileEntity>())).Do(call => added = call.Arg<SpecialistProfileEntity>());

        var profile = await _sut.CreateAsync(_userId, _lviv.CityId, CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal(_userId, added.UserId);
        Assert.Equal("Europe/Kyiv", added.TimeZoneId);
        Assert.Equal(SpecialistStatus.Draft, profile.Status);
        Assert.Equal("Lviv", profile.CityName);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_ClientAccount_ThrowsForbiddenWithoutSaving()
    {
        _accounts.FindAsync(_userId, Arg.Any<CancellationToken>())
            .Returns(new AccountLookupResult(_userId, "Ann Lee", IsSpecialist: false, HasPhoto: false));

        await Assert.ThrowsAsync<SpecialistAccountRequiredException>(
            () => _sut.CreateAsync(_userId, _lviv.CityId, CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_UnknownAccount_ThrowsForbidden()
    {
        _accounts.FindAsync(_userId, Arg.Any<CancellationToken>()).Returns((AccountLookupResult?)null);

        await Assert.ThrowsAsync<SpecialistAccountRequiredException>(
            () => _sut.CreateAsync(_userId, _lviv.CityId, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAsync_UnknownCity_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<CityNotFoundException>(
            () => _sut.CreateAsync(_userId, Guid.CreateVersion7(), CancellationToken.None));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_ProfileAlreadyExists_ThrowsConflictWithoutSaving()
    {
        _profiles.ExistsForUserAsync(_userId, Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<ProfileAlreadyExistsException>(
            () => _sut.CreateAsync(_userId, _lviv.CityId, CancellationToken.None));

        _profiles.DidNotReceive().Add(Arg.Any<SpecialistProfileEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAsync_ExistingProfile_ReturnsItWithTheCityName()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _cairo.CityId, _cairo.TimeZoneId);
        _profiles.FindByUserIdAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        var profile = await _sut.GetAsync(_userId, CancellationToken.None);

        Assert.Equal(entity.Id, profile.Id);
        Assert.Equal("Cairo", profile.CityName);
    }

    [Fact]
    public async Task GetAsync_MissingProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(() => _sut.GetAsync(_userId, CancellationToken.None));
    }

    [Fact]
    public async Task ChangeCityAsync_ExistingProfile_UpdatesCityAndZoneAndSaves()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdForUpdateAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        var profile = await _sut.ChangeCityAsync(_userId, _cairo.CityId, CancellationToken.None);

        Assert.Equal(_cairo.CityId, entity.CityId);
        Assert.Equal("Africa/Cairo", entity.TimeZoneId);
        Assert.Equal("Cairo", profile.CityName);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ChangeCityAsync_MissingProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.ChangeCityAsync(_userId, _cairo.CityId, CancellationToken.None));
    }

    [Fact]
    public async Task ChangeCityAsync_UnknownCity_ThrowsAndKeepsTheOldCity()
    {
        var entity = SpecialistProfileEntity.Create(_userId, _lviv.CityId, _lviv.TimeZoneId);
        _profiles.FindByUserIdForUpdateAsync(_userId, Arg.Any<CancellationToken>()).Returns(entity);

        await Assert.ThrowsAsync<CityNotFoundException>(
            () => _sut.ChangeCityAsync(_userId, Guid.CreateVersion7(), CancellationToken.None));

        Assert.Equal(_lviv.CityId, entity.CityId);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    private static LocationLookupResult City(string name, string timeZoneId) =>
        new(Guid.CreateVersion7(), name, Guid.CreateVersion7(), "Region", Guid.CreateVersion7(), "Country", "XX", timeZoneId, "UAH");
}
