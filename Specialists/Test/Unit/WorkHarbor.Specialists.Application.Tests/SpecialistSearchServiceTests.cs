using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Application.Tests;

public class SpecialistSearchServiceTests
{
    private readonly ISpecialistSearchQuery _query = Substitute.For<ISpecialistSearchQuery>();
    private readonly ILocationLookup _locations = Substitute.For<ILocationLookup>();
    private readonly IAccountLookup _accounts = Substitute.For<IAccountLookup>();
    private readonly IClock _clock = Substitute.For<IClock>();
    private readonly Guid _cityId = Guid.CreateVersion7();
    private readonly Guid _callerId = Guid.CreateVersion7();
    private readonly SpecialistSearchService _sut;

    public SpecialistSearchServiceTests()
    {
        _locations.FindCityAsync(_cityId, Arg.Any<CancellationToken>())
            .Returns(SearchTestData.City(_cityId, "Europe/Kyiv", "UAH"));
        _accounts.FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<Guid, AccountCard>());
        _query.SearchAsync(Arg.Any<SpecialistSearchCriteria>(), Arg.Any<CancellationToken>())
            .Returns(new SpecialistRowPage([], 0));
        _sut = new SpecialistSearchService(_query, _locations, _clock, new SpecialistCardBuilder(_accounts));
    }

    [Fact]
    public async Task SearchAsync_UnknownCity_Throws()
    {
        await Assert.ThrowsAsync<CityNotFoundException>(() => _sut.SearchAsync(
            _callerId, Filter(Guid.CreateVersion7(), availableNow: false), new PageRequest(1, 20), CancellationToken.None));
    }

    [Fact]
    public async Task SearchAsync_AvailableNow_PassesTheLocalDayAndTimeOfTheCity()
    {
        // Sunday 23:30 UTC is already Monday 01:30 in Kyiv (winter).
        _clock.UtcNow.Returns(new DateTime(2026, 1, 4, 23, 30, 0, DateTimeKind.Utc));

        await _sut.SearchAsync(_callerId, Filter(_cityId, availableNow: true), new PageRequest(1, 20), CancellationToken.None);

        await _query.Received(1).SearchAsync(
            Arg.Is<SpecialistSearchCriteria>(c => c != null && c.OpenAt == new LocalMoment(DayOfWeek.Monday, new TimeOnly(1, 30))),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SearchAsync_NotAvailableNow_PassesNoMoment()
    {
        await _sut.SearchAsync(_callerId, Filter(_cityId, availableNow: false), new PageRequest(1, 20), CancellationToken.None);

        await _query.Received(1).SearchAsync(
            Arg.Is<SpecialistSearchCriteria>(c => c != null && c.OpenAt == null && c.CallerUserId == _callerId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SearchAsync_Rows_BecomeCardsWithNamesSnippetAndCurrency()
    {
        var row = SearchTestData.Row(_cityId, new string('a', 200));
        _query.SearchAsync(Arg.Any<SpecialistSearchCriteria>(), Arg.Any<CancellationToken>())
            .Returns(new SpecialistRowPage([row], 7));
        var photoId = Guid.CreateVersion7();
        _accounts.FindManyAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<Guid, AccountCard> { [row.UserId] = new(row.UserId, "Ann Lee", photoId, null) });

        var page = await _sut.SearchAsync(_callerId, Filter(_cityId, availableNow: false), new PageRequest(2, 5), CancellationToken.None);

        var card = Assert.Single(page.Items);
        Assert.Equal(("Ann Lee", photoId, "UAH", BioSnippet.MaxLength), (card.FullName, card.PhotoFileId, card.CurrencyCode, card.BioSnippet?.Length));
        Assert.Equal((2, 5, 7), (page.Page, page.PageSize, page.Total));
    }

    private static SpecialistSearchFilter Filter(Guid cityId, bool availableNow) =>
        new(cityId, null, null, null, null, availableNow, SpecialistSort.Recommended);
}
