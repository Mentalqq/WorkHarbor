using WorkHarbor.Locations.Application.Suggestions;
using WorkHarbor.Locations.Domain.Entities;
using WorkHarbor.Locations.Domain.Exceptions;

namespace WorkHarbor.Locations.Application.Tests.Suggestions;

public class CitySuggestionServiceTests
{
    private readonly ICitySuggestionRepository _suggestions = Substitute.For<ICitySuggestionRepository>();
    private readonly ILocationsUnitOfWork _unitOfWork = Substitute.For<ILocationsUnitOfWork>();
    private readonly CitySuggestionService _sut;
    private readonly Guid _userId = Guid.CreateVersion7();

    public CitySuggestionServiceTests()
    {
        _sut = new CitySuggestionService(_suggestions, _unitOfWork);
    }

    [Fact]
    public async Task SuggestAsync_ValidSuggestion_StoresItForTheUserWithOneSave()
    {
        CitySuggestionEntity? added = null;
        _suggestions.When(r => r.Add(Arg.Any<CitySuggestionEntity>())).Do(call => added = call.Arg<CitySuggestionEntity>());

        await _sut.SuggestAsync(_userId, "ua", " Ternopil ", 49.55, 25.59, CancellationToken.None);

        Assert.NotNull(added);
        Assert.Equal("UA", added.CountryCode);
        Assert.Equal("Ternopil", added.Name);
        Assert.Equal(49.55, added.Latitude);
        Assert.Equal(25.59, added.Longitude);
        Assert.Equal(_userId, added.RequestedByUserId);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SuggestAsync_InvalidSuggestion_ThrowsWithoutSaving()
    {
        await Assert.ThrowsAsync<DomainRuleViolationException>(
            () => _sut.SuggestAsync(_userId, "UKR", "Ternopil", 49.55, 25.59, CancellationToken.None));

        _suggestions.DidNotReceive().Add(Arg.Any<CitySuggestionEntity>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
