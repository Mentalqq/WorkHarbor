using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Application.Trades;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Application.Tests;

public class AvailabilityServiceTests
{
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly IAvailabilityRepository _windows = ProfileServiceTestFactory.EmptyWindows();
    private readonly ISpecialistsUnitOfWork _unitOfWork = Substitute.For<ISpecialistsUnitOfWork>();
    private readonly SpecialistProfileEntity _profile;
    private readonly AvailabilityService _sut;

    public AvailabilityServiceTests()
    {
        _profile = SpecialistProfileEntity.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Europe/Kyiv");
        _profiles.FindByUserIdAsync(_profile.UserId, Arg.Any<CancellationToken>()).Returns(_profile);
        _profiles.FindByUserIdForGuardedChangeAsync(_profile.UserId, Arg.Any<CancellationToken>()).Returns(_profile);
        _windows.ListForUpdateAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([]);

        var profileService = ProfileServiceTestFactory.CreateReader(
            _profiles,
            Substitute.For<ISpecialistTradeRepository>(),
            Substitute.For<ISpecialistServiceRepository>(),
            _windows,
            ProfileServiceTestFactory.EmptyMethods(),
            _unitOfWork,
            _profile);
        _sut = new AvailabilityService(_profiles, _windows, _unitOfWork, profileService);
    }

    private static AvailabilityWindowInput Window(DayOfWeek day, int startHour, int endHour) =>
        new(day, new TimeOnly(startHour, 0), new TimeOnly(endHour, 0));

    [Fact]
    public async Task SetAsync_ValidWeek_LoadsTheProfileForAGuardedChange()
    {
        await _sut.SetAsync(_profile.UserId, [Window(DayOfWeek.Monday, 9, 18)], CancellationToken.None);

        await _profiles.Received(1).FindByUserIdForGuardedChangeAsync(_profile.UserId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_ValidWeek_AddsEveryWindowAndSavesOnce()
    {
        var added = new List<AvailabilityWindowEntity>();
        _windows.When(w => w.Add(Arg.Any<AvailabilityWindowEntity>())).Do(call => added.AddRange(call.Args().OfType<AvailabilityWindowEntity>()));

        await _sut.SetAsync(
            _profile.UserId, [Window(DayOfWeek.Monday, 9, 18), Window(DayOfWeek.Friday, 22, 6)], CancellationToken.None);

        Assert.Equal(2, added.Count);
        Assert.All(added, w => Assert.Equal(_profile.Id, w.SpecialistProfileId));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_ExistingWindows_AreReplaced()
    {
        var old = AvailabilityWindowEntity.Create(_profile.Id, DayOfWeek.Tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0));
        _windows.ListForUpdateAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([old]);

        await _sut.SetAsync(_profile.UserId, [Window(DayOfWeek.Monday, 9, 18)], CancellationToken.None);

        _windows.Received(1).Remove(old);
        _windows.Received(1).Add(Arg.Any<AvailabilityWindowEntity>());
    }

    [Fact]
    public async Task SetAsync_EmptyList_ClearsTheWeek()
    {
        var old = AvailabilityWindowEntity.Create(_profile.Id, DayOfWeek.Tuesday, new TimeOnly(9, 0), new TimeOnly(17, 0));
        _windows.ListForUpdateAsync(_profile.Id, Arg.Any<CancellationToken>()).Returns([old]);

        await _sut.SetAsync(_profile.UserId, [], CancellationToken.None);

        _windows.Received(1).Remove(old);
        _windows.DidNotReceive().Add(Arg.Any<AvailabilityWindowEntity>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_OverlappingWindows_ThrowsWithoutChangingAnything()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(() => _sut.SetAsync(
            _profile.UserId, [Window(DayOfWeek.Monday, 9, 13), Window(DayOfWeek.Monday, 12, 18)], CancellationToken.None));

        _windows.DidNotReceive().Add(Arg.Any<AvailabilityWindowEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetAsync_EqualStartAndEnd_Throws()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(
            () => _sut.SetAsync(_profile.UserId, [Window(DayOfWeek.Monday, 9, 9)], CancellationToken.None));
    }

    [Fact]
    public async Task SetAsync_MissingProfile_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.SetAsync(Guid.CreateVersion7(), [Window(DayOfWeek.Monday, 9, 18)], CancellationToken.None));
    }
}
