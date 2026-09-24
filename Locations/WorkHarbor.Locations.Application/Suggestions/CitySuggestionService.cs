using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Suggestions;

public sealed class CitySuggestionService
{
    private readonly ICitySuggestionRepository _suggestions;
    private readonly ILocationsUnitOfWork _unitOfWork;

    public CitySuggestionService(ICitySuggestionRepository suggestions, ILocationsUnitOfWork unitOfWork)
    {
        _suggestions = suggestions;
        _unitOfWork = unitOfWork;
    }

    public async Task SuggestAsync(
        Guid userId, string countryCode, string name, double latitude, double longitude, CancellationToken cancellationToken)
    {
        _suggestions.Add(CitySuggestionEntity.Create(countryCode, name, latitude, longitude, userId));

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
