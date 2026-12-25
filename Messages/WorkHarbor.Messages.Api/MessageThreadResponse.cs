using WorkHarbor.Messages.Application.Conversations;

namespace WorkHarbor.Messages.Api;

public sealed record MessageThreadResponse(IReadOnlyList<MessageResponse> Items, long OtherReadSequence, bool CanSend)
{
    public static MessageThreadResponse From(MessageThread thread) =>
        new(thread.Items.Select(MessageResponse.From).ToList(), thread.OtherReadSequence, thread.CanSend);
}
