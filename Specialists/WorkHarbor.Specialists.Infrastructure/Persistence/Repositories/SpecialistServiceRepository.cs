using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Services;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

public sealed class SpecialistServiceRepository : ISpecialistServiceRepository
{
    private readonly SpecialistsModuleDbContext _db;

    public SpecialistServiceRepository(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ProfileServiceItem>> ListByProfileAsync(
        Guid specialistProfileId, CancellationToken cancellationToken) =>
        await (from service in _db.SpecialistServices.AsNoTracking()
               join catalog in _db.CatalogServices.AsNoTracking() on service.CatalogServiceId equals catalog.Id
               where service.SpecialistProfileId == specialistProfileId
               orderby service.CreatedAt, service.Id
               select new ProfileServiceItem(service.Id, service.CatalogServiceId, catalog.TradeId, service.Price))
            .ToListAsync(cancellationToken);

    public Task<SpecialistServiceEntity?> FindForUpdateAsync(
        Guid specialistProfileId, Guid serviceId, CancellationToken cancellationToken) =>
        _db.SpecialistServices.SingleOrDefaultAsync(
            s => s.SpecialistProfileId == specialistProfileId && s.Id == serviceId, cancellationToken);

    public void Add(SpecialistServiceEntity service) => _db.SpecialistServices.Add(service);

    public void Remove(SpecialistServiceEntity service) => _db.SpecialistServices.Remove(service);
}
