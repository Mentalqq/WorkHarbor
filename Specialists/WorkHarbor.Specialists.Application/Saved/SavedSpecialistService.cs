using WorkHarbor.Locations.Contracts;
using WorkHarbor.SharedKernel.Exceptions;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Search;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Saved;

public sealed class SavedSpecialistService
{
    private readonly ISavedSpecialistRepository _saved;
    private readonly ISpecialistProfileRepository _profiles;
    private readonly ISpecialistSearchQuery _query;
    private readonly ISpecialistsUnitOfWork _unitOfWork;
    private readonly ILocationLookup _locations;
    private readonly SpecialistCardBuilder _cards;

    public SavedSpecialistService(
        ISavedSpecialistRepository saved,
        ISpecialistProfileRepository profiles,
        ISpecialistSearchQuery query,
        ISpecialistsUnitOfWork unitOfWork,
        ILocationLookup locations,
        SpecialistCardBuilder cards)
    {
        _saved = saved;
        _profiles = profiles;
        _query = query;
        _unitOfWork = unitOfWork;
        _locations = locations;
        _cards = cards;
    }

    public async Task SaveAsync(Guid userId, Guid specialistProfileId, CancellationToken cancellationToken)
    {
        var profile = await _profiles.FindByIdAsync(specialistProfileId, cancellationToken);
        if (profile is not { IsListed: true })
            throw new SpecialistProfileNotFoundException();

        if (await _saved.ExistsAsync(userId, specialistProfileId, cancellationToken))
            return;

        _saved.Add(SavedSpecialistEntity.Create(userId, specialistProfileId));
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (SpecialistAlreadySavedException)
        {
            // A concurrent request saved it first: the wanted state holds.
        }
    }

    public async Task RemoveAsync(Guid userId, Guid specialistProfileId, CancellationToken cancellationToken)
    {
        var saved = await _saved.FindForUpdateAsync(userId, specialistProfileId, cancellationToken);
        if (saved is null)
            return;

        _saved.Remove(saved);
        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            // Rows are only inserted or soft-deleted, so a conflict means another request already removed it.
        }
    }

    public async Task<SpecialistCardPage> ListAsync(Guid userId, PageRequest page, CancellationToken cancellationToken)
    {
        var rows = await _query.ListSavedAsync(userId, page, cancellationToken);

        var currencies = new Dictionary<Guid, string>();
        foreach (var cityId in rows.Rows.Select(row => row.CityId).Distinct())
            currencies[cityId] = (await _locations.GetProfileCityAsync(cityId, cancellationToken)).CurrencyCode;

        return await _cards.BuildAsync(rows, page, currencies, cancellationToken);
    }
}
