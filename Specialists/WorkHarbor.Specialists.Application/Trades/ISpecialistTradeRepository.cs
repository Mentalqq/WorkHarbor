using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Application.Trades;

public interface ISpecialistTradeRepository
{
    Task<IReadOnlyList<Guid>> ListTradeIdsAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SpecialistTradeEntity>> ListForUpdateAsync(Guid specialistProfileId, CancellationToken cancellationToken);

    void Add(SpecialistTradeEntity selection);

    void Remove(SpecialistTradeEntity selection);
}
