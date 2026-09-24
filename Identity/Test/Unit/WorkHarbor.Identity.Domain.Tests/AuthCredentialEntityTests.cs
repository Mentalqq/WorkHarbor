using WorkHarbor.Identity.Domain.Entities;
using WorkHarbor.Identity.Domain.Enums;
using WorkHarbor.Identity.Domain.Exceptions;

namespace WorkHarbor.Identity.Domain.Tests;

public class AuthCredentialEntityTests
{
    private const string Phone = "+380501234567";

    [Fact]
    public void CreateFromPhone_ValidPhone_SetsProviderSubjectAndPhone()
    {
        var credential = AuthCredentialEntity.CreateFromPhone(Phone);

        Assert.Equal(AuthProvider.Phone, credential.Provider);
        Assert.Equal(Phone, credential.ExternalSubject);
        Assert.Equal(Phone, credential.Phone);
        Assert.Null(credential.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("380501234567")]
    [InlineData("+0501234567")]
    [InlineData("+38050")]
    [InlineData("+380501234567\n")]
    public void CreateFromPhone_InvalidPhone_Throws(string phone)
    {
        Assert.Throws<DomainRuleViolationException>(() => AuthCredentialEntity.CreateFromPhone(phone));
    }

    [Fact]
    public void CreateFromExternal_ValidInput_KeepsProviderSubjectAndTrimmedEmail()
    {
        var credential = AuthCredentialEntity.CreateFromExternal(AuthProvider.Google, "sub-1", " a@b.com ");

        Assert.Equal(AuthProvider.Google, credential.Provider);
        Assert.Equal("sub-1", credential.ExternalSubject);
        Assert.Equal("a@b.com", credential.Email);
        Assert.Null(credential.Phone);
    }

    [Fact]
    public void CreateFromExternal_BlankEmail_StoresNull()
    {
        var credential = AuthCredentialEntity.CreateFromExternal(AuthProvider.Apple, "sub-1", " ");

        Assert.Null(credential.Email);
    }

    [Theory]
    [InlineData(AuthProvider.Phone)]
    [InlineData((AuthProvider)42)]
    public void CreateFromExternal_NonExternalProvider_Throws(AuthProvider provider)
    {
        Assert.Throws<DomainRuleViolationException>(() => AuthCredentialEntity.CreateFromExternal(provider, "sub-1", null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateFromExternal_BlankSubject_Throws(string subject)
    {
        Assert.Throws<DomainRuleViolationException>(
            () => AuthCredentialEntity.CreateFromExternal(AuthProvider.Google, subject, null));
    }
}
