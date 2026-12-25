using WorkHarbor.Messages.Application.Conversations;

namespace WorkHarbor.Messages.Api;

public sealed record MessageResponse(Guid Id, Guid ClientMessageId, long Sequence, string Body, DateTime SentAt, bool IsMine)
{
    public static MessageResponse From(MessageView view) =>
        new(view.Id, view.ClientMessageId, view.Sequence, view.Body, view.SentAt, view.IsMine);
}
