namespace WorkHarbor.Identity.Application.Auth;

public interface IAccessTokenIssuer
{
    string Issue(Guid userId, Guid authCredentialId, Guid sessionId);
}
