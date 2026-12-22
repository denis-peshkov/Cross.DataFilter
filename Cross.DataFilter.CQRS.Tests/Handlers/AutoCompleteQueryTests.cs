namespace Cross.DataFilter.CQRS.Tests.Handlers;

public sealed record TestEntityAutoCompleteQuery : AutoCompleteQuery<TestEntityFilter>
{
    public TestEntityAutoCompleteQuery(
        int? page,
        int? pageSize,
        IReadOnlyCollection<SortingDto>? sorting,
        TestEntityFilter filter)
        : base(page, pageSize, sorting, filter)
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
        var query = new TestEntityAutoCompleteQuery(
            2,
            10,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
            },
            new TestEntityFilter());

        // Act
        IHasPaging paging = query;

        // Assert
        Assert.That(paging.Page, Is.EqualTo(2));
        Assert.That(paging.PageSize, Is.EqualTo(10));
        Assert.That(query.Sorting!.Single().SortPropertyName, Is.EqualTo("Name"));
        Assert.That(query.Sorting.Single().SortDirection, Is.EqualTo(SortDirectionEnum.Asc));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenFirstPage_WhenHandleAutoComplete_ThenReturnsPageAndHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(1, 2, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(Enumerable.Select<NamedDto, string>(result.Data, x => x.Name), Is.EqualTo(new[] { "Test 1", "Test 2" }));
        Assert.That(result.HasMore, Is.True);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenOverflowingPageOffset_WhenHandleAutoComplete_ThenReturnsEmptyWithoutHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(4294969, 500, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data, Is.Empty);
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenNoPaging_WhenHandleAutoComplete_ThenReturnsAllWithoutHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(null, null, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(Enumerable.Select<NamedDto, string>(result.Data, x => x.Name), Is.EqualTo(new[] { "Test 1", "Test 2", "Test 3", "Test 4", "Test 5" }));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenPageWithoutPageSize_WhenHandleAutoComplete_ThenReturnsAllWithoutHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(2, null, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data, Has.Count.EqualTo(5));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenSecondPage_WhenHandleAutoComplete_ThenReturnsNextRowsAndHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(2, 2, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(Enumerable.Select<NamedDto, string>(result.Data, x => x.Name), Is.EqualTo(new[] { "Test 3", "Test 4" }));
        Assert.That(result.HasMore, Is.True);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenLastPage_WhenHandleAutoComplete_ThenReturnsRemainderWithoutHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(3, 2, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(Enumerable.Select<NamedDto, string>(result.Data, x => x.Name), Is.EqualTo(new[] { "Test 5" }));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenPageBeyondData_WhenHandleAutoComplete_ThenReturnsEmptyWithoutHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(10, 2, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data, Is.Empty);
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenNullSorting_WhenHandleAutoComplete_ThenSortsByDefaultName()
    {
        // Arrange
        await using var dbContext = CreateSeededContext(
            new TestEntity { Id = 1, Name = "Zed" },
            new TestEntity { Id = 2, Name = "Ann" },
            new TestEntity { Id = 3, Name = "Mia" });
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(1, 3, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(Enumerable.Select<NamedDto, string>(result.Data, x => x.Name), Is.EqualTo(new[] { "Ann", "Mia", "Zed" }));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenNullSortingAndDuplicateNames_WhenHandleAutoComplete_ThenBreaksTiesById()
    {
        // Arrange
        await using var dbContext = CreateSeededContext(
            new TestEntity { Id = 3, Name = "Ann" },
            new TestEntity { Id = 1, Name = "Ann" },
            new TestEntity { Id = 2, Name = "Bob" });
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(1, 3, null, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data.Select(x => $"{x.Name}:{x.Id}"), Is.EqualTo(new[] { "Ann:1", "Ann:3", "Bob:2" }));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenSortById_WhenHandleAutoComplete_ThenReturnsIdOrder()
    {
        // Arrange
        await using var dbContext = CreateSeededContext(
            new TestEntity { Id = 1, Name = "Zed" },
            new TestEntity { Id = 2, Name = "Ann" },
            new TestEntity { Id = 3, Name = "Mia" });
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(
            1,
            3,
            new[]
            {
                new SortingDto { SortPropertyName = "Id", SortDirection = SortDirectionEnum.Asc }
            },
            new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(Enumerable.Select<NamedDto, string>(result.Data, x => x.Name), Is.EqualTo(new[] { "Zed", "Ann", "Mia" }));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenDescendingSort_WhenHandleAutoComplete_ThenReturnsSortedPage()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(
            1,
            2,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Desc }
            },
            new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(Enumerable.Select<NamedDto, string>(result.Data, x => x.Name), Is.EqualTo(new[] { "Test 5", "Test 4" }));
        Assert.That(result.HasMore, Is.True);
    }

    private static TestDbContext CreateSeededContext(params TestEntity[] entities)
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase($"AutoCompleteTestDb-{Guid.NewGuid()}")
            .Options;
        var dbContext = new TestDbContext(options);
        if (entities.Length == 0)
        {
            entities = new[]
            {
                new TestEntity { Id = 1, Name = "Test 1" },
                new TestEntity { Id = 2, Name = "Test 2" },
                new TestEntity { Id = 3, Name = "Test 3" },
                new TestEntity { Id = 4, Name = "Test 4" },
                new TestEntity { Id = 5, Name = "Test 5" }
            };
        }

        dbContext.TestEntities.AddRange(entities);
        dbContext.SaveChanges();
        return dbContext;
    }
}
