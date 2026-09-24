namespace WorkHarbor.Identity.Application.Auth;

public sealed class InvalidExternalTokenException() : Exception("The external identity token was rejected.");
