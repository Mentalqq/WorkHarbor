using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Profiles;

public sealed class SpecialistProfileReader
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly ProfileContentsLoader _contents;
    private readonly IAccountLookup _accounts;
    private readonly ILocationLookup _locations;

    public SpecialistProfileReader(
        ISpecialistProfileRepository profiles,
        ProfileContentsLoader contents,
        IAccountLookup accounts,
        ILocationLookup locations)
    {
        _profiles = profiles;
        _contents = contents;
        _accounts = accounts;
        _locations = locations;
    }

    public async Task<SpecialistProfile> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await _profiles.FindByUserIdAsync(userId, cancellationToken)
            ?? throw new SpecialistProfileNotFoundException();

        return await ReadAsync(profile, userId, cancellationToken);
    }

    public async Task<SpecialistProfile> ReadAsync(
        SpecialistProfileEntity profile, Guid userId, CancellationToken cancellationToken)
    {
        // Locations never hard-deletes a city, so a missing one is a data fault, not a client error.
        var city = await _locations.FindCityAsync(profile.CityId, cancellationToken)
            ?? throw new InvalidOperationException($"City {profile.CityId} of a specialist profile no longer exists.");

        var account = await _accounts.FindAsync(userId, cancellationToken);
        var contents = await _contents.LoadAsync(profile.Id, account?.HasPhoto == true, cancellationToken);

        return SpecialistProfile.From(profile, city, contents, account?.FullName);
    }
}
