using WorkHarbor.SharedKernel;
using WorkHarbor.Specialists.Domain.Exceptions;

namespace WorkHarbor.Specialists.Domain.Entities;

public sealed class SpecialistTradeEntity : BaseEntity
{
    public const int MaxPerProfile = 5;

    public Guid SpecialistProfileId { get; private set; }

    public Guid TradeId { get; private set; }

    private SpecialistTradeEntity(Guid specialistProfileId, Guid tradeId)
    {
        SpecialistProfileId = specialistProfileId;
        TradeId = tradeId;
    }

    public static SpecialistTradeEntity Create(Guid specialistProfileId, Guid tradeId)
    {
        if (specialistProfileId == Guid.Empty)
            throw new DomainRuleViolationException("A trade selection belongs to a specialist profile.");
        if (tradeId == Guid.Empty)
            throw new DomainRuleViolationException("A trade selection points at a trade.");

        return new SpecialistTradeEntity(specialistProfileId, tradeId);
    }
}
