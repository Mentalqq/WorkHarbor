namespace WorkHarbor.Specialists.Application.Search;

public interface ISpecialistSearchQuery
{
    // Live, visible profiles of the city except the caller's own.
    Task<SpecialistRowPage> SearchAsync(SpecialistSearchCriteria criteria, CancellationToken cancellationToken);

    // Live, visible profiles the user saved, latest saved first.
    Task<SpecialistRowPage> ListSavedAsync(Guid userId, PageRequest page, CancellationToken cancellationToken);
}
