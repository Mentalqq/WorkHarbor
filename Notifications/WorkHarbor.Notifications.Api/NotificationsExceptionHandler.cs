using WorkHarbor.Notifications.Application.Preferences;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.Notifications.Api;

public sealed class NotificationsExceptionHandler : ProblemExceptionHandler
{
    public NotificationsExceptionHandler(IProblemDetailsService problemDetailsService)
        : base(problemDetailsService)
    {
    }

    protected override (int Status, string Title)? Map(Exception exception) => exception switch
    {
        InvalidPreferencesException => (StatusCodes.Status400BadRequest, "Invalid request."),
        _ => null,
    };
}
