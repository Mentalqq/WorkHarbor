using FluentValidation;

namespace WorkHarbor.Messages.Api;

public sealed class ListMessagesRequestValidator : AbstractValidator<ListMessagesRequest>
{
    public ListMessagesRequestValidator()
    {
        RuleFor(x => x.After).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Before).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Before).Null().When(x => x.After is not null)
            .WithMessage("Use either after or before, not both.");
        RuleFor(x => x.Limit).InclusiveBetween(1, ListMessagesRequest.MaxLimit);
    }
}
