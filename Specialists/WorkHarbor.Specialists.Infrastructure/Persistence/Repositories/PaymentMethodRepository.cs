using Microsoft.EntityFrameworkCore;
using WorkHarbor.Specialists.Application.Payments;
using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Infrastructure.Persistence.Repositories;

public sealed class PaymentMethodRepository : IPaymentMethodRepository
{
    private readonly SpecialistsModuleDbContext _db;

    public PaymentMethodRepository(SpecialistsModuleDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<PaymentMethod>> ListMethodsAsync(Guid specialistProfileId, CancellationToken cancellationToken) =>
        await _db.SpecialistPaymentMethods.AsNoTracking()
            .Where(m => m.SpecialistProfileId == specialistProfileId)
            .OrderBy(m => m.Method)
            .Select(m => m.Method)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SpecialistPaymentMethodEntity>> ListForUpdateAsync(
        Guid specialistProfileId, CancellationToken cancellationToken) =>
        await _db.SpecialistPaymentMethods.Where(m => m.SpecialistProfileId == specialistProfileId).ToListAsync(cancellationToken);

    public void Add(SpecialistPaymentMethodEntity method) => _db.SpecialistPaymentMethods.Add(method);

    public void Remove(SpecialistPaymentMethodEntity method) => _db.SpecialistPaymentMethods.Remove(method);
}
