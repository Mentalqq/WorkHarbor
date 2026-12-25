using WorkHarbor.Messages.Application.Conversations;

namespace WorkHarbor.Messages.Api;

public sealed record ConversationPageResponse(IReadOnlyList<ConversationResponse> Items, int Page, int PageSize, int Total)
{
    public static ConversationPageResponse From(ConversationPage page) =>
        new(page.Items.Select(ConversationResponse.From).ToList(), page.Page, page.PageSize, page.Total);
}
