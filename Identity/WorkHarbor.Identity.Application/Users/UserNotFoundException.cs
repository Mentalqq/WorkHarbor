namespace WorkHarbor.Identity.Application.Users;

public sealed class UserNotFoundException() : Exception("No user matches the current session.");
