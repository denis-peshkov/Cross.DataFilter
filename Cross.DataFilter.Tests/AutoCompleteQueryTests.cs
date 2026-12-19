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
        Assert.That(result.Data.Select(x => x.Name), Is.EqualTo(new[] { "Test 1", "Test 2" }));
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

    private static TestDbContext CreateSeededContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase($"AutoCompleteTestDb-{Guid.NewGuid()}")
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
