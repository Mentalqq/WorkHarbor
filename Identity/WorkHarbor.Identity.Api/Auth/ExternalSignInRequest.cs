namespace WorkHarbor.Identity.Api.Auth;

public sealed record ExternalSignInRequest(string Provider, string IdToken);
