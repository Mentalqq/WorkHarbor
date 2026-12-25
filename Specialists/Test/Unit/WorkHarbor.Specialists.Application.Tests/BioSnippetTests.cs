using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Application.Tests;

public class BioSnippetTests
{
    [Fact]
    public void From_NoBio_ReturnsNull()
    {
        Assert.Null(BioSnippet.From(null));
    }

    [Fact]
    public void From_BioAtTheLimit_IsUnchanged()
    {
        var bio = new string('a', BioSnippet.MaxLength);

        Assert.Equal(bio, BioSnippet.From(bio));
    }

    [Fact]
    public void From_LongBio_CutsAtTheLastWholeWord()
    {
        var bio = new string('a', 130) + " " + new string('b', 30);

        Assert.Equal(new string('a', 130) + "…", BioSnippet.From(bio));
    }

    [Fact]
    public void From_WordEndingExactlyAtTheLimit_IsKept()
    {
        var bio = new string('a', 139) + " tail";

        Assert.Equal(new string('a', 139) + "…", BioSnippet.From(bio));
    }

    [Fact]
    public void From_OneLongWord_IsCutToTheLimitIncludingTheEllipsis()
    {
        var snippet = BioSnippet.From(new string('a', 200));

        Assert.Equal(new string('a', 139) + "…", snippet);
    }

    [Fact]
    public void From_SurrogatePairAtTheCut_IsNotSplit()
    {
        var bio = new string('a', 138) + "\U0001F527" + new string('b', 10);

        Assert.Equal(new string('a', 138) + "…", BioSnippet.From(bio));
    }
}
