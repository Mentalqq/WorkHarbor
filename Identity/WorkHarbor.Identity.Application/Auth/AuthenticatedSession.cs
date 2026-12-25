using WorkHarbor.Identity.Application.Users;

namespace WorkHarbor.Identity.Application.Auth;

public sealed record AuthenticatedSession(SessionTokens Tokens, UserProfile User);
