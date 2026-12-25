using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Profiles;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

public sealed class SpecialistProfileRepository : ISpecialistProfileRepository
{
    private readonly SpecialistsModuleDbContext _db;

    public SpecialistProfileRepository(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public Task<SpecialistProfileEntity?> FindByIdAsync(Guid specialistProfileId, CancellationToken cancellationToken) =>
        _db.SpecialistProfiles.AsNoTracking().SingleOrDefaultAsync(p => p.Id == specialistProfileId, cancellationToken);

    public Task<SpecialistProfileEntity?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken) =>
        _db.SpecialistProfiles.AsNoTracking().SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public Task<SpecialistProfileEntity?> FindByUserIdForUpdateAsync(Guid userId, CancellationToken cancellationToken) =>
        _db.SpecialistProfiles.SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public async Task<SpecialistProfileEntity?> FindByUserIdForGuardedChangeAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await _db.SpecialistProfiles.SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (profile is not null)
            _db.Entry(profile).State = EntityState.Modified;

        return profile;
    }

    public Task<bool> ExistsForUserAsync(Guid userId, CancellationToken cancellationToken) =>
        _db.SpecialistProfiles.AnyAsync(p => p.UserId == userId, cancellationToken);

    public void Add(SpecialistProfileEntity profile) => _db.SpecialistProfiles.Add(profile);
}
