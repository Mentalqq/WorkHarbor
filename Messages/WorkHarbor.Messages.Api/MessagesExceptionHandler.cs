using WorkHarbor.Messages.Application.Conversations;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Messages.Api;

public sealed class MessagesExceptionHandler : ProblemExceptionHandler
{
    public MessagesExceptionHandler(IProblemDetailsService problemDetailsService)
        : base(problemDetailsService)
    {
    }

    protected override (int Status, string Title)? Map(Exception exception) => exception switch
    {
        ConversationNotFoundException => (StatusCodes.Status404NotFound, "Conversation not found."),
        MessagingClosedException => (StatusCodes.Status409Conflict, "Conflict."),
        _ => null,
    };
}
