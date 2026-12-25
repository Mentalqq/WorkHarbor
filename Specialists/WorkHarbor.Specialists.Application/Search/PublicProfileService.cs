using WorkHarbor.Identity.Contracts;
using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Photos;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Saved;

namespace WorkHarbor.Specialists.Application.Search;

public sealed class PublicProfileService
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly ProfileContentsLoader _contents;
    private readonly ITradeCatalogRepository _catalog;
    private readonly ISavedSpecialistRepository _saved;
    private readonly IAccountLookup _accounts;
    private readonly ILocationLookup _locations;

    public PublicProfileService(
        ISpecialistProfileRepository profiles,
        ProfileContentsLoader contents,
        ITradeCatalogRepository catalog,
        ISavedSpecialistRepository saved,
        IAccountLookup accounts,
        ILocationLookup locations)
    {
        _profiles = profiles;
        _contents = contents;
        _catalog = catalog;
        _saved = saved;
        _accounts = accounts;
        _locations = locations;
    }

    public async Task<PublicProfile> GetAsync(
        Guid callerUserId, Guid specialistProfileId, CancellationToken cancellationToken)
    {
        var profile = await _profiles.FindByIdAsync(specialistProfileId, cancellationToken);
        if (profile is null || (profile.UserId != callerUserId && !profile.IsListed))
            throw new SpecialistProfileNotFoundException();

        var city = await _locations.GetProfileCityAsync(profile.CityId, cancellationToken);
        var account = (await _accounts.FindManyAsync([profile.UserId], cancellationToken)).GetValueOrDefault(profile.UserId);
        var contents = await _contents.LoadAsync(
            profile.Id, account?.PhotoFileId is not null || account?.ExternalPhotoUrl is not null, cancellationToken);

        var trades = (await _catalog.ListTradesAsync(cancellationToken))
            .Where(trade => trade.IsEnabled)
            .OrderBy(trade => trade.SortOrder)
            .ToList();
        var tradeIds = trades.Select(trade => trade.Id).ToHashSet();
        var catalogServices = (await _catalog.ListServicesAsync(cancellationToken))
            .Where(service => service.IsEnabled && tradeIds.Contains(service.TradeId))
            .ToDictionary(service => service.Id);

        var services = contents.Services
            .Where(item => catalogServices.ContainsKey(item.CatalogServiceId))
            .Select(item => new PublicService(
                item.Id,
                item.CatalogServiceId,
                item.TradeId,
                catalogServices[item.CatalogServiceId].Key,
                catalogServices[item.CatalogServiceId].Name,
                item.Price))
            .ToList();

        return new PublicProfile(
            profile.Id,
            account?.FullName,
            account?.PhotoFileId,
            account?.ExternalPhotoUrl,
            BioSnippet.From(profile.Bio),
            profile.Bio,
            trades.Select(trade => trade.Id).Where(contents.TradeIds.Contains).ToList(),
            services.Count == 0 ? null : services.Min(service => service.Price),
            city.CurrencyCode,
            await _saved.ExistsAsync(callerUserId, profile.Id, cancellationToken),
            city.CityName,
            profile.TimeZoneId,
            contents.Photos.Select(photo => new ProfilePhoto(photo.FileId, photo.Position)).ToList(),
            services,
            ProfileAvailabilityWindow.InWeekOrder(contents.Windows),
            contents.PaymentMethods);
    }
}
