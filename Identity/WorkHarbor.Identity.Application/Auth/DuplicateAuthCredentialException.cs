namespace WorkHarbor.Identity.Application.Auth;

public sealed class DuplicateAuthCredentialException(Exception innerException)
    : Exception("An auth credential with this identity already exists.", innerException);
