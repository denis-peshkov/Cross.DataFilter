namespace Cross.DataFilter.CQRS.Tests.Handlers;

[TestFixture]
public class PaginationQueryWithTotalsTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenValidPagingAndSorting_WhenCreateQueryWithTotals_ThenPropertiesMatch()
    {
        // Arrange
        var query = new TestEntityPaginationQueryWithTotals(
            2,
            8,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
            },
            new TestEntityFilter { Name = "Test 1" });

        // Assert
        Assert.That(query.Page, Is.EqualTo(2));
        Assert.That(query.PageSize, Is.EqualTo(8));
        Assert.That(query.Filter!.Name, Is.EqualTo("Test 1"));
        Assert.That(query.Sorting!.Single().SortPropertyName, Is.EqualTo("Name"));
        Assert.That(query.Sorting.Single().SortDirection, Is.EqualTo(SortDirectionEnum.Asc));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenTotals_WhenCreatePaginatedResultWithTotals_ThenPropertiesMatch()
    {
        // Arrange
        var items = new List<TestEntity>
        {
            new TestEntity { Id = 1, Name = "Test" }
        };
        var totals = new TestEntityTotals { Count = 5 };

        // Act
        var result = new PaginatedResultWithTotals<TestEntity, TestEntityTotals>(2, 8, 1, items, totals);

        // Assert
        Assert.That(result.Data, Is.EqualTo(items));
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result.Page, Is.EqualTo(2));
        Assert.That(result.PageSize, Is.EqualTo(8));
        Assert.That(result.Totals, Is.SameAs(totals));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullFilter_WhenCreateQueryWithTotals_ThenPropertiesMatch()
    {
        // Arrange
        var query = new TestEntityPaginationQueryWithTotals(null, null, null, null);

        // Assert
        Assert.That(query.Page, Is.Null);
        Assert.That(query.PageSize, Is.Null);
        Assert.That(query.Sorting, Is.Null);
        Assert.That(query.Filter, Is.Null);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPagingWithoutFilter_WhenCreateQueryWithTotals_ThenPropertiesMatch()
    {
        // Arrange
        var query = new TestEntityPaginationQueryWithTotalsNoFilter(
            1,
            4,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Desc }
            });

        // Assert
        Assert.That(query.Page, Is.EqualTo(1));
        Assert.That(query.PageSize, Is.EqualTo(4));
        Assert.That(query.Sorting!.Single().SortPropertyName, Is.EqualTo("Name"));
        Assert.That(query.Sorting.Single().SortDirection, Is.EqualTo(SortDirectionEnum.Desc));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageWithoutPageSize_WhenValidateQueryWithTotals_ThenFails()
    {
        // Arrange
        var validator = new PaginatedQueryValidator();
        var query = new TestEntityPaginationQueryWithTotals(1, null, null, null);

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.False);
    }
}
