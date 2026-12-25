using FluentValidation;

namespace WorkHarbor.Messages.Api;

public sealed class MarkReadRequestValidator : AbstractValidator<MarkReadRequest>
{
    public MarkReadRequestValidator()
    {
        RuleFor(x => x.Sequence).NotNull().GreaterThanOrEqualTo(0);
    }
}
