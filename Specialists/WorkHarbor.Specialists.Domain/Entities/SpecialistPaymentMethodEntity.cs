using WorkHarbor.SharedKernel;
using WorkHarbor.Specialists.Domain.Enums;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class SpecialistPaymentMethodEntity : BaseEntity
{
    public Guid SpecialistProfileId { get; private set; }

    public PaymentMethod Method { get; private set; }

    private SpecialistPaymentMethodEntity(Guid specialistProfileId, PaymentMethod method)
    {
        SpecialistProfileId = specialistProfileId;
        Method = method;
    }

    public static SpecialistPaymentMethodEntity Create(Guid specialistProfileId, PaymentMethod method)
    {
        if (specialistProfileId == Guid.Empty)
            throw new DomainRuleViolationException("A payment method belongs to a specialist profile.");
        if (!Enum.IsDefined(method))
            throw new DomainRuleViolationException("Unknown payment method.");

        return new SpecialistPaymentMethodEntity(specialistProfileId, method);
    }
}
