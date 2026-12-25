using WorkHarbor.SharedKernel;
using WorkHarbor.SharedKernel.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class SavedSpecialistEntity : BaseEntity
{
    public Guid UserId { get; private set; }

    public Guid SpecialistProfileId { get; private set; }

    private SavedSpecialistEntity(Guid userId, Guid specialistProfileId)
    {
        UserId = userId;
        SpecialistProfileId = specialistProfileId;
    }

    public static SavedSpecialistEntity Create(Guid userId, Guid specialistProfileId)
    {
        if (userId == Guid.Empty)
            throw new DomainRuleViolationException("A saved specialist belongs to an account.");
        if (specialistProfileId == Guid.Empty)
            throw new DomainRuleViolationException("A saved specialist points at a specialist profile.");

        return new SavedSpecialistEntity(userId, specialistProfileId);
    }
}
