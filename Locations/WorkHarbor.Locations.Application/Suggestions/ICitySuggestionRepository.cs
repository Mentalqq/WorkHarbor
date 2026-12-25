using WorkHarbor.Locations.Domain.Entities;

namespace WorkHarbor.Locations.Application.Suggestions;

public interface ICitySuggestionRepository
{
    void Add(CitySuggestionEntity suggestion);
}
