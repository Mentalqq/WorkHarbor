using WorkHarbor.Locations.Contracts;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Application.Catalog;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Contracts;
using WorkHarbor.Specialists.Domain.Availability;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Application.Lookup;

public sealed class SpecialistLookupService : ISpecialistLookup
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly ISpecialistServiceRepository _services;
    private readonly ITradeCatalogRepository _catalog;
    private readonly IAvailabilityRepository _windows;
    private readonly ILocationLookup _locations;

    public SpecialistLookupService(
        ISpecialistProfileRepository profiles,
        ISpecialistServiceRepository services,
        ITradeCatalogRepository catalog,
        IAvailabilityRepository windows,
        ILocationLookup locations)
    {
        _profiles = profiles;
        _services = services;
        _catalog = catalog;
        _windows = windows;
        _locations = locations;
    }

    public async Task<SpecialistLookupResult?> FindAsync(Guid specialistId, CancellationToken cancellationToken) =>
        await ToResultAsync(await _profiles.FindByIdAsync(specialistId, cancellationToken), cancellationToken);

    public async Task<SpecialistLookupResult?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken) =>
        await ToResultAsync(await _profiles.FindByUserIdAsync(userId, cancellationToken), cancellationToken);

    public async Task<SpecialistServiceLookupResult?> FindServiceAsync(
        Guid specialistId, Guid serviceId, CancellationToken cancellationToken)
    {
        var services = await _services.ListByProfileAsync(specialistId, cancellationToken);
        var service = services.SingleOrDefault(item => item.Id == serviceId);
        if (service is null)
            return null;

        var catalogService = await _catalog.FindServiceAsync(service.CatalogServiceId, cancellationToken)
            ?? throw new InvalidOperationException($"Catalog service {service.CatalogServiceId} of a specialist no longer exists.");

        return new SpecialistServiceLookupResult(
            service.Id, service.CatalogServiceId, catalogService.Key, catalogService.Name, service.Price);
    }

    public async Task<IReadOnlyList<WorkingInterval>> GetWorkingIntervalsAsync(
        Guid specialistId, DateOnly date, CancellationToken cancellationToken)
    {
        var profile = await _profiles.FindByIdAsync(specialistId, cancellationToken);
        if (profile is null)
            return [];

        var windows = await _windows.ListByProfileAsync(profile.Id, cancellationToken);
        var intervals = IntervalClipping.Clip(
            AvailabilityConverter.ToUtcIntervals(date, profile.TimeZoneId, windows),
            AvailabilityConverter.LocalDay(date, profile.TimeZoneId));

        return intervals.Select(interval => new WorkingInterval(interval.StartUtc, interval.EndUtc)).ToList();
    }

    private async Task<SpecialistLookupResult?> ToResultAsync(
        SpecialistProfileEntity? profile, CancellationToken cancellationToken)
    {
        if (profile is null)
            return null;

        var city = await _locations.FindCityAsync(profile.CityId, cancellationToken)
            ?? throw new InvalidOperationException($"City {profile.CityId} of a specialist profile no longer exists.");

        return new SpecialistLookupResult(
            profile.Id,
            profile.UserId,
            IsBookable: profile is { Status: SpecialistStatus.Live, IsHidden: false },
            profile.TimeZoneId,
            city.CurrencyCode);
    }
}
