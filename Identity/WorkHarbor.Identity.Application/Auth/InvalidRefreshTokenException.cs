namespace WorkHarbor.Identity.Application.Auth;

public sealed class InvalidRefreshTokenException() : Exception("The refresh token is invalid or expired.");
