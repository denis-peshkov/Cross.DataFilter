namespace Cross.DataFilter.Tests.Filtering.Rule.Extensions;

[TestFixture]
public class FilterExtensionsTests
{
    private TestDbContext _dbContext;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase("FilterExtensionsTests")
            .Options;

        _dbContext = new TestDbContext(options);
        _dbContext.TestEntities.AddRange(
            new TestEntity { Id = 1, Name = "Alpha" },
            new TestEntity { Id = 2, Name = "Beta" },
            new TestEntity { Id = 3, Name = "Alphabet" });
        _dbContext.SaveChanges();
    }

    [TearDown]
    public void Cleanup()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public void GivenContainsRule_WhenApplyFiltering_ThenReturnsMatchingRowsOnly()
    {
        // Arrange
        var filter = new TestEntityFilter { Name = "Al-|-contains" };

        // Act
        var filtered = _dbContext.TestEntities.AsNoTracking().ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Alpha", "Alphabet" }));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenFilteredQuery_WhenPaginate_ThenSortsAndPagesAfterFilter()
    {
        // Arrange
        var filter = new TestEntityFilter { Name = "Al-|-contains" };
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Desc }
        };

        // Act
        var filtered = _dbContext.TestEntities.AsNoTracking().ApplyFiltering(filter);
        var result = await filtered.PaginateAsync(1, 1, sorting, CancellationToken.None);

        // Assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Data, Has.Count.EqualTo(1));
        Assert.That(result.Data.Single().Name, Is.EqualTo("Alphabet"));
    }
}
