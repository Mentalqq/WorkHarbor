using System.Security.Claims;
using WorkHarbor.SharedKernel.AspNetCore;

namespace WorkHarbor.SharedKernel.Tests;

public class ClaimsPrincipalExtensionsTests
{
    private static ClaimsPrincipal With(string? subject) =>
        new(new ClaimsIdentity(subject is null ? Array.Empty<Claim>() : [new Claim("sub", subject)]));

    [Fact]
    public void GetUserId_GuidSubject_ReturnsIt()
    {
        var id = Guid.CreateVersion7();

        Assert.True(With(id.ToString()).HasUserId());
        Assert.Equal(id, With(id.ToString()).GetUserId());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void GetUserId_NoUsableSubject_Throws(string? subject)
    {
        Assert.False(With(subject).HasUserId());
        Assert.Throws<InvalidOperationException>(() => With(subject).GetUserId());
    }
}
