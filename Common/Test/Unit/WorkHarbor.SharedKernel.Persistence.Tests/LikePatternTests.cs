using WorkHarbor.SharedKernel.Persistence;

namespace WorkHarbor.SharedKernel.Persistence.Tests;

public class LikePatternTests
{
    [Theory]
    [InlineData("kyiv", "%kyiv%")]
    [InlineData("", "%%")]
    [InlineData("Київ", "%Київ%")]
    public void Contains_PlainText_WrapsInWildcards(string text, string expected) =>
        Assert.Equal(expected, LikePattern.Contains(text));

    [Theory]
    [InlineData("100%", "%100\\%%")]
    [InlineData("a_b", "%a\\_b%")]
    [InlineData("a\\b", "%a\\\\b%")]
    [InlineData("%_\\", "%\\%\\_\\\\%")]
    public void Contains_LikeMetacharacters_AreEscapedSoTheyMatchLiterally(string text, string expected) =>
        Assert.Equal(expected, LikePattern.Contains(text));
}
