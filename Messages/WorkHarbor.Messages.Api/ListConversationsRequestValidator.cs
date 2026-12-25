using FluentValidation;

namespace WorkHarbor.Messages.Api;

public sealed class ListConversationsRequestValidator : AbstractValidator<ListConversationsRequest>
{
    public ListConversationsRequestValidator()
    {
        RuleFor(x => x.Page).InclusiveBetween(1, ListConversationsRequest.MaxPage);
        RuleFor(x => x.PageSize).InclusiveBetween(1, ListConversationsRequest.MaxPageSize);
    }
}
