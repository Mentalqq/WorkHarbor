using WorkHarbor.Specialists.Domain.Entities;
using WorkHarbor.Specialists.Domain.Enums;

namespace WorkHarbor.Specialists.Application.Payments;

public interface IPaymentMethodRepository
{
    Task<IReadOnlyList<PaymentMethod>> ListMethodsAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SpecialistPaymentMethodEntity>> ListForUpdateAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    void Add(SpecialistPaymentMethodEntity method);

    void Remove(SpecialistPaymentMethodEntity method);
}
