using WorkHarbor.Specialists.Application.Search;

namespace WorkHarbor.Specialists.Application.Tests;

public class PageRequestTests
{
    [Fact]
    public void From_NothingGiven_IsTheFirstPageOfTheDefaultSize()
    {
        Assert.Equal(new PageRequest(1, PageRequest.DefaultPageSize), PageRequest.From(null, null));
    }

    [Theory]
    [InlineData(1, 20, 0)]
    [InlineData(3, 20, 40)]
    [InlineData(int.MaxValue, 50, int.MaxValue)]
    public void Offset_AnyPage_NeverOverflows(int page, int pageSize, int expected)
    {
        Assert.Equal(expected, new PageRequest(page, pageSize).Offset);
    }
}
