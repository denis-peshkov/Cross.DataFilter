namespace Cross.DataFilter.CQRS.Tests.Handlers;

public sealed record TestGroupedAutoCompleteQuery
    : GroupedAutoCompleteQuery<TestEntityFilter, int, string>
{
    public TestGroupedAutoCompleteQuery(int? page, int? pageSize, TestEntityFilter filter)
        : base(page, pageSize, filter)
    {
    }
}

public sealed record TestGroupedAutoCompleteQueryNoFilter
    : GroupedAutoCompleteQuery<int, string>
{
    public TestGroupedAutoCompleteQueryNoFilter(int? page, int? pageSize)
        : base(page, pageSize)
    {
    }
}

[TestFixture]
public class GroupedAutoCompleteQueryTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPagedGroupedQuery_WhenReadAsIHasPaging_ThenPageAndPageSizeMatch()
    {
        // Arrange
        var query = new TestGroupedAutoCompleteQuery(2, 10, new TestEntityFilter { Name = "Tpl" });

        // Act
        IHasPaging paging = query;

        // Assert
        Assert.That(paging.Page, Is.EqualTo(2));
        Assert.That(paging.PageSize, Is.EqualTo(10));
        Assert.That(query.Filter.Name, Is.EqualTo("Tpl"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullPaging_WhenCreateGroupedQuery_ThenPagingIsNull()
    {
        // Arrange
        var query = new TestGroupedAutoCompleteQuery(null, null, new TestEntityFilter());

        // Assert
        Assert.That(query.Page, Is.Null);
        Assert.That(query.PageSize, Is.Null);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPagingWithoutFilter_WhenCreateGroupedQuery_ThenPropertiesMatch()
    {
        // Arrange
        var query = new TestGroupedAutoCompleteQueryNoFilter(1, 4);

        // Assert
        Assert.That(query.Page, Is.EqualTo(1));
        Assert.That(query.PageSize, Is.EqualTo(4));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageSizeWithoutPage_WhenValidateGroupedQuery_ThenFails()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator<TestGroupedAutoCompleteQuery>();
        var query = new TestGroupedAutoCompleteQuery(null, 10, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenValidPaging_WhenValidateGroupedQuery_ThenSucceeds()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator<TestGroupedAutoCompleteQuery>();
        var query = new TestGroupedAutoCompleteQuery(1, 500, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }
}
