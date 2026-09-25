using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Domain.Availability;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Availability;

public sealed class AvailabilityService
{
    private readonly ISpecialistProfileRepository _profiles;
    private readonly IAvailabilityRepository _windows;
    private readonly ISpecialistsUnitOfWork _unitOfWork;
    private readonly SpecialistProfileReader _reader;

    public AvailabilityService(
        ISpecialistProfileRepository profiles,
        IAvailabilityRepository windows,
        ISpecialistsUnitOfWork unitOfWork,
        SpecialistProfileReader reader)
    {
        _profiles = profiles;
        _windows = windows;
        _unitOfWork = unitOfWork;
        _reader = reader;
    }

    public async Task<SpecialistProfile> SetAsync(
        Guid userId, IReadOnlyCollection<AvailabilityWindowInput> windows, CancellationToken cancellationToken)
    {
        var profile = await _profiles.FindByUserIdForGuardedChangeAsync(userId, cancellationToken)
            ?? throw new SpecialistProfileNotFoundException();

        var replacement = windows
            .Select(window => AvailabilityWindowEntity.Create(profile.Id, window.DayOfWeek, window.Start, window.End))
            .ToList();
        WeeklyAvailability.EnsureValid(replacement);

        foreach (var existing in await _windows.ListForUpdateAsync(profile.Id, cancellationToken))
            _windows.Remove(existing);
        foreach (var window in replacement)
            _windows.Add(window);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _reader.GetAsync(userId, cancellationToken);
    }
}
