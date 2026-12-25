using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Lookup;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Contracts;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

public class SpecialistLookupServiceTests
{
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly ISpecialistServiceRepository _services = Substitute.For<ISpecialistServiceRepository>();
    private readonly ITradeCatalogRepository _catalog = Substitute.For<ITradeCatalogRepository>();
    private readonly IAvailabilityRepository _windows = ProfileServiceTestFactory.EmptyWindows();
    private readonly ILocationLookup _locations = Substitute.For<ILocationLookup>();
    private readonly SpecialistProfileEntity _profile =
        SpecialistProfileEntity.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Europe/Kyiv");
    private readonly SpecialistLookupService _sut;

    public SpecialistLookupServiceTests()
    {
        _profiles.FindByIdAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns(_profile);
        _profiles.FindByUserIdAsync(_profile.UserId, Arg.Any<CancellationToken>()).Returns(_profile);
        _services.ListByProfileAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns([]);
        _locations.FindCityAsync(_profile.CityId, Arg.Any<CancellationToken>()).Returns(new LocationLookupResult(
            _profile.CityId, "Lviv", Guid.CreateVersion7(), "Lviv Oblast", Guid.CreateVersion7(), "Ukraine", "UA", "Europe/Kyiv", "UAH"));
        _sut = new SpecialistLookupService(_profiles, _services, _catalog, _windows, _locations);
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    [InlineData(false, false, false)]
    public async Task FindAsync_ExistingProfile_IsBookableOnlyWhenLiveAndVisible(bool isLive, bool isHidden, bool expected)
    {
        if (isLive)
            _profile.Publish(DateTime.UnixEpoch);
        _profile.SetHidden(isHidden);

        var result = await _sut.FindAsync(_profile.Id, CancellationToken.None);

        Assert.Equal(new SpecialistLookupResult(_profile.Id, _profile.UserId, expected, "Europe/Kyiv", "UAH"), result);
    }

    [Fact]
    public async Task FindByUserIdAsync_ExistingProfile_ReturnsTheProfileId()
    {
        var result = await _sut.FindByUserIdAsync(_profile.UserId, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(_profile.Id, result.SpecialistId);
    }

    [Fact]
    public async Task FindAsync_UnknownProfile_ReturnsNull()
    {
        Assert.Null(await _sut.FindAsync(Guid.CreateVersion7(), CancellationToken.None));
    }

    [Fact]
    public async Task FindServiceAsync_ServiceOfTheSpecialist_CombinesPriceWithTheCatalogName()
    {
        var catalogService = CatalogServiceEntity.Create(Guid.CreateVersion7(), "pipe-repair", "Pipe repair", 1, isEnabled: true);
        var item = new ProfileServiceItem(Guid.CreateVersion7(), catalogService.Id, catalogService.TradeId, 150m);
        _services.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([item]);
        _catalog.FindServiceAsync(catalogService.Id, Arg.Any<CancellationToken>()).Returns(catalogService);

        var result = await _sut.FindServiceAsync(_profile.Id, item.Id, CancellationToken.None);

        Assert.Equal(new SpecialistServiceLookupResult(item.Id, catalogService.Id, "pipe-repair", "Pipe repair", 150m), result);
    }

    [Fact]
    public async Task FindServiceAsync_ServiceOfAnotherSpecialist_ReturnsNull()
    {
        var item = new ProfileServiceItem(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), 150m);
        _services.ListByProfileAsync(Guid.CreateVersion7(), Arg.Any<CancellationToken>()).Returns([item]);

        Assert.Null(await _sut.FindServiceAsync(_profile.Id, item.Id, CancellationToken.None));
    }

    [Fact]
    public async Task GetWorkingIntervalsAsync_OvernightWindow_IsClippedToTheLocalDay()
    {
        _windows.ListByProfileAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns(
            [AvailabilityWindowEntity.Create(_profile.Id, DayOfWeek.Monday, new TimeOnly(22, 0), new TimeOnly(6, 0))]);

        var intervals = await _sut.GetWorkingIntervalsAsync(_profile.Id, new DateOnly(2026, 1, 5), CancellationToken.None);

        var start = new DateTime(2026, 1, 5, 20, 0, 0, DateTimeKind.Utc);
        Assert.Equal([new WorkingInterval(start, start.AddHours(2))], intervals);
    }

    [Fact]
    public async Task GetWorkingIntervalsAsync_UnknownProfile_ReturnsNothing()
    {
        Assert.Empty(await _sut.GetWorkingIntervalsAsync(Guid.CreateVersion7(), new DateOnly(2026, 1, 5), CancellationToken.None));
    }
}
