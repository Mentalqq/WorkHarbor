namespace WorkHarbor.Messages.Application.Conversations;

public sealed record MessageThread(IReadOnlyList<MessageView> Items, long OtherReadSequence, bool CanSend);
