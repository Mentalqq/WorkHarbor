using WorkHarbor.Messages.Domain.Entities;

namespace WorkHarbor.Messages.Application.Conversations;

internal static class MessageViews
{
    public static MessageView From(MessageEntity message, Guid viewerUserId) =>
        new(message.Id, message.ClientMessageId, message.Sequence, message.Body, message.CreatedAt,
            message.SenderUserId == viewerUserId);
}
