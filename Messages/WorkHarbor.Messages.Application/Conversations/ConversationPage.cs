namespace WorkHarbor.Messages.Application.Conversations;

public sealed record ConversationPage(IReadOnlyList<ConversationSummary> Items, int Page, int PageSize, int Total);
