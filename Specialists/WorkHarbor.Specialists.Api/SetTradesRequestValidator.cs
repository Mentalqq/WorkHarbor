using FluentValidation;
using WorkHarbor.Specialists.Domain.Entities;

namespace WorkHarbor.Specialists.Api;

public sealed class SetTradesRequestValidator : AbstractValidator<SetTradesRequest>
{
    public SetTradesRequestValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.TradeIds).NotNull()
            .Must(ids => ids is { Count: >= 1 and <= SpecialistTradeEntity.MaxPerProfile })
            .WithMessage($"Pick 1-{SpecialistTradeEntity.MaxPerProfile} trades.")
            .Must(ids => ids is not null && ids.All(id => id != Guid.Empty))
            .WithMessage("Trade ids must not be empty.")
            .Must(ids => ids is not null && ids.Distinct().Count() == ids.Count)
            .WithMessage("Trades must not repeat.");
    }
}
