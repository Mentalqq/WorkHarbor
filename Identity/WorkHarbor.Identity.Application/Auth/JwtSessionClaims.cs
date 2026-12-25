namespace WorkHarbor.Identity.Application.Auth;

// "sub" is the account id (JwtRegisteredClaimNames.Sub); the issuer and the bearer readers must agree on these two names.
public static class JwtSessionClaims
{
    public const string AuthCredentialId = "lid";

    public const string SessionId = "sid";
}
