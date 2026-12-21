namespace Cross.DataFilter.CQRS.Tests.Handlers;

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

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenFirstPage_WhenHandleAutoComplete_ThenReturnsPageAndHasMore()
    {
        // Arrange
        await using var dbContext = CreateSeededContext();
        var handler = new TestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<TestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(1, 2, new TestEntityFilter());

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
        var query = new TestEntityAutoCompleteQuery(4294969, 500, new TestEntityFilter());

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
        var query = new TestEntityAutoCompleteQuery(null, null, new TestEntityFilter());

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
        var query = new TestEntityAutoCompleteQuery(2, null, new TestEntityFilter());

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
        var query = new TestEntityAutoCompleteQuery(2, 2, new TestEntityFilter());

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
        var query = new TestEntityAutoCompleteQuery(3, 2, new TestEntityFilter());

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
        var query = new TestEntityAutoCompleteQuery(10, 2, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result.Data, Is.Empty);
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenOrderByNameDisabled_WhenHandleAutoComplete_ThenKeepsQueryOrder()
    {
        // Arrange
        await using var dbContext = CreateSeededContext(
            new TestEntity { Id = 1, Name = "Zed" },
            new TestEntity { Id = 2, Name = "Ann" },
            new TestEntity { Id = 3, Name = "Mia" });
        var handler = new UnorderedTestEntityAutoCompleteQueryHandler(
            Mock.Of<ILogger<UnorderedTestEntityAutoCompleteQueryHandler>>(),
            dbContext);
        var query = new TestEntityAutoCompleteQuery(1, 3, new TestEntityFilter());

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(Enumerable.Select<NamedDto, string>(result.Data, x => x.Name), Is.EqualTo(new[] { "Zed", "Ann", "Mia" }));
        Assert.That(result.HasMore, Is.False);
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

public class UnorderedTestEntityAutoCompleteQueryHandler
    : AutoCompleteQueryHandler<TestEntityAutoCompleteQuery, TestEntityFilter>
{
    private readonly TestDbContext _dbContext;

    public UnorderedTestEntityAutoCompleteQueryHandler(
        ILogger<UnorderedTestEntityAutoCompleteQueryHandler> logger,
        TestDbContext dbContext)
        : base(logger)
    {
        _dbContext = dbContext;
    }

    protected override bool OrderByName => false;

    public override IQueryable<NamedDto> GetQuery(TestEntityFilter filter)
        => _dbContext.TestEntities
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new NamedDto { Id = x.Id, Name = x.Name });
}
