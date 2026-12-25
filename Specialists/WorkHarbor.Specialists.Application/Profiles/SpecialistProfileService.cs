using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.SharedKernel.Time;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Profiles;

public sealed class SpecialistProfileService
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly ISpecialistsUnitOfWork _unitOfWork;
    private readonly IAccountLookup _accounts;
    private readonly ILocationLookup _locations;
    private readonly SpecialistProfileReader _reader;
    private readonly IClock _clock;

    public SpecialistProfileService(
        ISpecialistProfileRepository profiles,
        ISpecialistsUnitOfWork unitOfWork,
        IAccountLookup accounts,
        ILocationLookup locations,
        SpecialistProfileReader reader,
        IClock clock)
    {
        _profiles = profiles;
        _unitOfWork = unitOfWork;
        _accounts = accounts;
        _locations = locations;
        _reader = reader;
        _clock = clock;
    }

    public async Task<SpecialistProfile> CreateAsync(Guid userId, Guid cityId, CancellationToken cancellationToken)
    {
        var account = await _accounts.FindAsync(userId, cancellationToken);
        if (account is not { IsSpecialist: true })
            throw new SpecialistAccountRequiredException();

        var city = await FindCityAsync(cityId, cancellationToken);

        if (await _profiles.ExistsForUserAsync(userId, cancellationToken))
            throw new ProfileAlreadyExistsException();

        var profile = SpecialistProfileEntity.Create(userId, city.CityId, city.TimeZoneId);
        _profiles.Add(profile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return SpecialistProfile.From(profile, city, ProfileContents.Empty(account.HasPhoto), account.FullName);
    }

    public Task<SpecialistProfile> GetAsync(Guid userId, CancellationToken cancellationToken) =>
        _reader.GetAsync(userId, cancellationToken);

    public async Task<SpecialistProfile> ChangeCityAsync(Guid userId, Guid cityId, CancellationToken cancellationToken)
    {
        var profile = await FindForUpdateAsync(userId, cancellationToken);
        var city = await FindCityAsync(cityId, cancellationToken);

        profile.ChangeCity(city.CityId, city.TimeZoneId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.ReadAsync(profile, userId, cancellationToken);
    }

    public async Task<SpecialistProfile> SetBioAsync(Guid userId, string? bio, CancellationToken cancellationToken)
    {
        var profile = await FindForUpdateAsync(userId, cancellationToken);

        profile.SetBio(bio);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.ReadAsync(profile, userId, cancellationToken);
    }

    public async Task<SpecialistProfile> SetVisibilityAsync(Guid userId, bool isHidden, CancellationToken cancellationToken)
    {
        var profile = await FindForUpdateAsync(userId, cancellationToken);

        profile.SetHidden(isHidden);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.ReadAsync(profile, userId, cancellationToken);
    }

    public async Task<SpecialistProfile> PublishAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await FindForUpdateAsync(userId, cancellationToken);

        var missing = (await _reader.ReadAsync(profile, userId, cancellationToken)).Steps.MissingForPublishing();
        if (missing.Count > 0)
            throw new ProfileIncompleteException(missing);

        profile.Publish(_clock.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.ReadAsync(profile, userId, cancellationToken);
    }

    private async Task<SpecialistProfileEntity> FindForUpdateAsync(Guid userId, CancellationToken cancellationToken) =>
        await _profiles.FindByUserIdForUpdateAsync(userId, cancellationToken) ?? throw new SpecialistProfileNotFoundException();

    private async Task<LocationLookupResult> FindCityAsync(Guid cityId, CancellationToken cancellationToken) =>
        await _locations.FindCityAsync(cityId, cancellationToken) ?? throw new CityNotFoundException();
}
