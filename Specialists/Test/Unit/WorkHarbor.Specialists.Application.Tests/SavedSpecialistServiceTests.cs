using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.SharedKernel.Exceptions;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Saved;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Tests;

public class SavedSpecialistServiceTests
{
    private readonly ISavedSpecialistRepository _saved = Substitute.For<ISavedSpecialistRepository>();
    private readonly ISpecialistProfileRepository _profiles = Substitute.For<ISpecialistProfileRepository>();
    private readonly ISpecialistSearchQuery _query = Substitute.For<ISpecialistSearchQuery>();
    private readonly ISpecialistsUnitOfWork _unitOfWork = Substitute.For<ISpecialistsUnitOfWork>();
    private readonly ILocationLookup _locations = Substitute.For<ILocationLookup>();
    private readonly IAccountLookup _accounts = Substitute.For<IAccountLookup>();
    private readonly Guid _userId = Guid.CreateVersion7();
    private readonly SavedSpecialistService _sut;

    public SavedSpecialistServiceTests()
    {
        _accounts.FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<Guid, AccountCard>());
        _sut = new SavedSpecialistService(
            _saved, _profiles, _query, _unitOfWork, _locations, new SpecialistCardBuilder(_accounts));
    }

    [Fact]
    public async Task SaveAsync_ListedProfile_AddsAndSaves()
    {
        var profile = Listed();

        await _sut.SaveAsync(_userId, profile.Id, CancellationToken.None);

        _saved.Received(1).Add(Arg.Is<SavedSpecialistEntity>(s => s != null && s.UserId == _userId && s.SpecialistProfileId == profile.Id));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SaveAsync_AlreadySaved_DoesNothing()
    {
        var profile = Listed();
        _saved.ExistsAsync(_userId, profile.Id, Arg.Any<CancellationToken>()).Returns(true);

        await _sut.SaveAsync(_userId, profile.Id, CancellationToken.None);

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SaveAsync_ConcurrentSaveWon_Succeeds()
    {
        var profile = Listed();
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new SpecialistAlreadySavedException(new InvalidOperationException())));

        var exception = await Record.ExceptionAsync(() => _sut.SaveAsync(_userId, profile.Id, CancellationToken.None));

        Assert.Null(exception);
    }

    [Fact]
    public async Task SaveAsync_DraftProfile_ThrowsNotFound()
    {
        var draft = SpecialistProfileEntity.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "Europe/Kyiv");
        _profiles.FindByIdAsync(draft.Id, Arg.Any<CancellationToken>()).Returns(draft);

        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.SaveAsync(_userId, draft.Id, CancellationToken.None));
    }

    [Fact]
    public async Task SaveAsync_HiddenProfile_ThrowsNotFound()
    {
        var profile = Listed();
        profile.SetHidden(true);

        await Assert.ThrowsAsync<SpecialistProfileNotFoundException>(
            () => _sut.SaveAsync(_userId, profile.Id, CancellationToken.None));
    }

    [Fact]
    public async Task RemoveAsync_NotSaved_DoesNothing()
    {
        await _sut.RemoveAsync(_userId, Guid.CreateVersion7(), CancellationToken.None);

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveAsync_ConcurrentRemoveWon_Succeeds()
    {
        var saved = SavedSpecialistEntity.Create(_userId, Guid.CreateVersion7());
        _saved.FindForUpdateAsync(_userId, saved.SpecialistProfileId, Arg.Any<CancellationToken>()).Returns(saved);
        _unitOfWork.SaveChangesAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new ConcurrencyConflictException(new InvalidOperationException())));

        var exception = await Record.ExceptionAsync(
            () => _sut.RemoveAsync(_userId, saved.SpecialistProfileId, CancellationToken.None));

        Assert.Null(exception);
        _saved.Received(1).Remove(saved);
    }

    [Fact]
    public async Task ListAsync_SeveralCities_LooksEachCityUpOnce()
    {
        var lviv = Guid.CreateVersion7();
        var cairo = Guid.CreateVersion7();
        _locations.FindCityAsync(lviv, Arg.Any<CancellationToken>()).Returns(SearchTestData.City(lviv, "Europe/Kyiv", "UAH"));
        _locations.FindCityAsync(cairo, Arg.Any<CancellationToken>()).Returns(SearchTestData.City(cairo, "Africa/Cairo", "EGP"));
        _query.ListSavedAsync(_userId, Arg.Any<PageRequest>(), Arg.Any<CancellationToken>()).Returns(new SpecialistRowPage(
            [SearchTestData.Row(lviv), SearchTestData.Row(cairo), SearchTestData.Row(lviv)], 3));

        var page = await _sut.ListAsync(_userId, new PageRequest(1, 20), CancellationToken.None);

        Assert.Equal(["UAH", "EGP", "UAH"], page.Items.Select(card => card.CurrencyCode));
        await _locations.Received(1).FindCityAsync(lviv, Arg.Any<CancellationToken>());
        await _accounts.Received(1).FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>());
    }

    private SpecialistProfileEntity Listed()
    {
        var profile = SearchTestData.LiveProfile();
        _profiles.FindByIdAsync(profile.Id, Arg.Any<CancellationToken>()).Returns(profile);
        return profile;
    }
}
