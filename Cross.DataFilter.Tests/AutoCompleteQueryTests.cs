namespace Cross.DataFilter.Tests;

public sealed record TestEntityAutoCompleteQuery : AutoCompleteQuery<TestEntityFilter>
{
    public TestEntityAutoCompleteQuery(int? page, int? pageSize, TestEntityFilter filter)
        : base(page, pageSize, filter)
    {
    }
}

[TestFixture]
public class AutoCompleteQueryTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPagedAutoCompleteQuery_WhenReadAsIHasPaging_ThenPageAndPageSizeMatch()
    {
        // Arrange
        var query = new TestEntityAutoCompleteQuery(2, 10, new TestEntityFilter());

        // Act
        IHasPaging paging = query;

        // Assert
        Assert.That(paging.Page, Is.EqualTo(2));
        Assert.That(paging.PageSize, Is.EqualTo(10));
    }
}
