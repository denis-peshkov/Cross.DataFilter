namespace Cross.DataFilter.CQRS.Tests.Handlers;

public sealed record TestGroupedAutoCompleteQuery
    : GroupedAutoCompleteQuery<TestEntityFilter, int, string>
{
    public TestGroupedAutoCompleteQuery(
        int? page,
        int? pageSize,
        IReadOnlyCollection<SortingDto>? sorting,
        TestEntityFilter filter)
        : base(page, pageSize, sorting, filter)
    {
    }
}

public sealed record TestGroupedAutoCompleteQueryNoFilter
    : GroupedAutoCompleteQuery<int, string>
{
    public TestGroupedAutoCompleteQueryNoFilter(
        int? page,
        int? pageSize,
        IReadOnlyCollection<SortingDto>? sorting)
        : base(page, pageSize, sorting)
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
        var query = new TestGroupedAutoCompleteQuery(
            2,
            10,
            new[]
            {
                new SortingDto { SortPropertyName = "Value", SortDirection = SortDirectionEnum.Asc }
            },
            new TestEntityFilter { Name = "Tpl" });

        // Act
        IHasPaging paging = query;

        // Assert
        Assert.That(paging.Page, Is.EqualTo(2));
        Assert.That(paging.PageSize, Is.EqualTo(10));
        Assert.That(query.Filter.Name, Is.EqualTo("Tpl"));
        Assert.That(query.Sorting!.Single().SortPropertyName, Is.EqualTo("Value"));
        Assert.That(query.Sorting.Single().SortDirection, Is.EqualTo(SortDirectionEnum.Asc));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullPaging_WhenCreateGroupedQuery_ThenPagingIsNull()
    {
        // Arrange
        var query = new TestGroupedAutoCompleteQuery(null, null, null, new TestEntityFilter());

        // Assert
        Assert.That(query.Page, Is.Null);
        Assert.That(query.PageSize, Is.Null);
        Assert.That(query.Sorting, Is.Null);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPagingWithoutFilter_WhenCreateGroupedQuery_ThenPropertiesMatch()
    {
        // Arrange
        var query = new TestGroupedAutoCompleteQueryNoFilter(
            1,
            4,
            new[]
            {
                new SortingDto { SortPropertyName = "Value", SortDirection = SortDirectionEnum.Desc }
            });

        // Assert
        Assert.That(query.Page, Is.EqualTo(1));
        Assert.That(query.PageSize, Is.EqualTo(4));
        Assert.That(query.Sorting!.Single().SortPropertyName, Is.EqualTo("Value"));
        Assert.That(query.Sorting.Single().SortDirection, Is.EqualTo(SortDirectionEnum.Desc));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageSizeWithoutPage_WhenValidateGroupedQuery_ThenFails()
    {
        // Arrange
        var validator = new AutoCompleteQueryValidator<TestGroupedAutoCompleteQuery>();
        var query = new TestGroupedAutoCompleteQuery(null, 10, null, new TestEntityFilter());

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
        var query = new TestGroupedAutoCompleteQuery(1, 500, null, new TestEntityFilter());

        // Act
        var result = validator.Validate(query);

        // Assert
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenFirstPage_WhenHandleGroupedAutoComplete_ThenReturnsPageAndHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityGroupedAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityGroupedAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestGroupedAutoCompleteQuery(1, 2, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data.Select(x => x.Value), Is.EqualTo(new[] { "Test 1", "Test 2" }));
        Assert.That(result.HasMore, Is.True);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenOverflowingPageOffset_WhenHandleGroupedAutoComplete_ThenReturnsEmptyWithoutHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityGroupedAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityGroupedAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestGroupedAutoCompleteQuery(4294969, 500, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data, Is.Empty);
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenNoPaging_WhenHandleGroupedAutoComplete_ThenReturnsAllWithoutHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityGroupedAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityGroupedAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestGroupedAutoCompleteQuery(null, null, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data.Select(x => x.Value), Is.EqualTo(new[] { "Test 1", "Test 2", "Test 3", "Test 4", "Test 5" }));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenNameFilter_WhenHandleGroupedAutoComplete_ThenReturnsMatchingRow()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityGroupedAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityGroupedAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestGroupedAutoCompleteQuery(1, 10, null, new TestEntityFilter { Name = "Test 4" });

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        var row = result.Data.Single();
        Assert.That(row.Key, Is.EqualTo(4));
        Assert.That(row.Value, Is.EqualTo("Test 4"));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenDescendingSort_WhenHandleGroupedAutoComplete_ThenReturnsSortedPage()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityGroupedAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityGroupedAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestGroupedAutoCompleteQuery(
            1,
            2,
            new[]
            {
                new SortingDto { SortPropertyName = "Value", SortDirection = SortDirectionEnum.Desc }
            },
            new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data.Select(x => x.Value), Is.EqualTo(new[] { "Test 5", "Test 4" }));
        Assert.That(result.HasMore, Is.True);
    }

    private static TestDbContext CreateSeededContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase($"GroupedAutoCompleteTestDb-{Guid.NewGuid()}")
            .Options;
        var dbContext = new TestDbContext(options);
        dbContext.TestEntities.AddRange(
            new TestEntity { Id = 1, Name = "Test 1" },
            new TestEntity { Id = 2, Name = "Test 2" },
            new TestEntity { Id = 3, Name = "Test 3" },
            new TestEntity { Id = 4, Name = "Test 4" },
            new TestEntity { Id = 5, Name = "Test 5" });
        dbContext.SaveChanges();
        return dbContext;
    }
}
