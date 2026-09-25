using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Availability;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

public sealed class AvailabilityRepository : IAvailabilityRepository
{
    private readonly SpecialistsModuleDbContext _db;

    public AvailabilityRepository(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AvailabilityWindowEntity>> ListByProfileAsync(
        Guid specialistProfileId, CancellationToken cancellationToken) =>
        await _db.AvailabilityWindows.AsNoTracking()
            .Where(w => w.SpecialistProfileId == specialistProfileId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AvailabilityWindowEntity>> ListForUpdateAsync(
        Guid specialistProfileId, CancellationToken cancellationToken) =>
        await _db.AvailabilityWindows.Where(w => w.SpecialistProfileId == specialistProfileId).ToListAsync(cancellationToken);

    public void Add(AvailabilityWindowEntity window) => _db.AvailabilityWindows.Add(window);

    public void Remove(AvailabilityWindowEntity window) => _db.AvailabilityWindows.Remove(window);
}
