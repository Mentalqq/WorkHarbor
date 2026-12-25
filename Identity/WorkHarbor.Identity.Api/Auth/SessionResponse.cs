using WorkHarbor.Identity.Api.Users;
using WorkHarbor.Identity.Application.Auth;

namespace WorkHarbor.Identity.Api.Auth;

public sealed record SessionResponse(string AccessToken, string RefreshToken, CurrentUserResponse User)
{
    public static SessionResponse From(AuthenticatedSession session) =>
        new(session.Tokens.AccessToken, session.Tokens.RefreshToken, CurrentUserResponse.From(session.User));
}
