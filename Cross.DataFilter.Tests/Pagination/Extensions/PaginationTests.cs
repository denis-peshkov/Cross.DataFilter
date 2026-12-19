using Cross.DataFilter.Pagination.Dtos;
using Cross.DataFilter.Sorting.Dtos;
using Cross.DataFilter.Sorting.Enums;

namespace Cross.DataFilter.Tests;

[TestFixture]
public class PaginationTests
{
    private TestDbContext _dbContext;

    private ILogger<TestEntityPaginationQueryHandler> logger;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase("TestDb")
            .Options;

        _dbContext = new TestDbContext(options);

        // Seed test data
        _dbContext.TestEntities.AddRange(new[]
        {
            new TestEntity { Id = 1, Name = "Test 1" },
            new TestEntity { Id = 2, Name = "Test 2" },
            new TestEntity { Id = 3, Name = "Test 3" },
            new TestEntity { Id = 4, Name = "Test 4" },
            new TestEntity { Id = 5, Name = "Test 5" }
        });

        _dbContext.SaveChanges();

        logger = Mock.Of<ILogger<TestEntityPaginationQueryHandler>>();
    }

    [TearDown]
    public void Cleanup()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenValidPagingAndSorting_WhenCreateQuery_ThenPropertiesMatch()
    {
        // Arrange
        var query = new TestEntityPaginationQuery(
            2,
            8,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
            },
            null);

        // Assert
        Assert.That(query.Page, Is.EqualTo(2));
        Assert.That(query.PageSize, Is.EqualTo(8));
        Assert.That(query.Sorting.First().SortPropertyName, Is.EqualTo("Name"));
        Assert.That(query.Sorting.First().SortDirection, Is.EqualTo(SortDirectionEnum.Asc));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenItems_WhenCreatePaginatedResult_ThenPropertiesMatch()
    {
        // Arrange
        var items = new List<TestEntity>
        {
            new TestEntity { Id = 1, Name = "Test" }
        };

        var result = new PaginatedResult<TestEntity>(2, 8, 1, items);

        // Assert
        Assert.That(result.Data, Is.EqualTo(items));
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result.Page, Is.EqualTo(2));
        Assert.That(result.PageSize, Is.EqualTo(8));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenGroupedItem_WhenCreateGroupedResult_ThenPropertiesMatch()
    {
        // Arrange
        var item = new GroupedItemDto<int, string>
        {
            GroupName = "Status",
            Status = true,
            Key = 7,
            Value = "Open"
        };
        var result = new GroupedAutoCompleteResult<int, string>
        {
            Data = new[] { item },
            HasMore = false
        };

        // Assert
        Assert.That(result.Data.Single().GroupName, Is.EqualTo("Status"));
        Assert.That(result.Data.Single().Status, Is.True);
        Assert.That(result.Data.Single().Key, Is.EqualTo(7));
        Assert.That(result.Data.Single().Value, Is.EqualTo("Open"));
        Assert.That(result.HasMore, Is.False);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenSeededEntities_WhenHandleFirstPage_ThenReturnsPaginatedResult()
    {
        // Arrange
        var query = new TestEntityPaginationQuery(
            1,
            2,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
            },
            null);

        var handler = new TestEntityPaginationQueryHandler(logger, _dbContext);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Data.Count, Is.EqualTo(2));
        Assert.That(result.Count, Is.EqualTo(5));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenPageBeyondData_WhenHandle_ThenReturnsEmptyPageWithTotalCount()
    {
        // Arrange
        var query = new TestEntityPaginationQuery(
            10,
            999,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
            },
            null);

        var handler = new TestEntityPaginationQueryHandler(logger, _dbContext);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Data, Is.Empty);
        Assert.That(result.Count, Is.EqualTo(5));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSecondPage_WhenApplyPagingOnEnumerable_ThenSkipsFirstPage()
    {
        // Arrange
        var rows = CreatePagingRows();

        // Act
        var page = rows.ApplyPaging(page: 2, pageSize: 2).ToList();

        // Assert
        Assert.That(page.Select(x => x.Id), Is.EqualTo(new[] { 3, 4 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenOverflowingPageOffset_WhenApplyPagingOnEnumerable_ThenReturnsEmpty()
    {
        // Arrange
        var rows = CreatePagingRows();

        // Act
        var page = rows.ApplyPaging(page: 65537, pageSize: 65536).ToList();

        // Assert
        Assert.That(page, Is.Empty);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMaxPageSizeOnLaterPage_WhenApplyPagingOnEnumerable_ThenReturnsEmpty()
    {
        // Arrange
        var rows = CreatePagingRows();

        // Act
        var page = rows.ApplyPaging(page: 3, pageSize: int.MaxValue).ToList();

        // Assert
        Assert.That(page, Is.Empty);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenOverflowingPageOffset_WhenApplyPagingOnQueryable_ThenReturnsEmpty()
    {
        // Arrange
        var rows = CreatePagingRows().AsQueryable().OrderBy(x => x.Id);

        // Act
        var page = rows.ApplyPaging(page: 65537, pageSize: 65536).ToList();

        // Assert
        Assert.That(page, Is.Empty);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSecondPage_WhenApplyPagingOnQueryable_ThenSkipsFirstPage()
    {
        // Arrange
        var rows = CreatePagingRows().AsQueryable().OrderBy(x => x.Id);

        // Act
        var page = rows.ApplyPaging(page: 2, pageSize: 2).ToList();

        // Assert
        Assert.That(page.Select(x => x.Id), Is.EqualTo(new[] { 3, 4 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMaxPageSizeOnLaterPage_WhenApplyPagingOnQueryable_ThenReturnsEmpty()
    {
        // Arrange
        var rows = CreatePagingRows().AsQueryable().OrderBy(x => x.Id);

        // Act
        var page = rows.ApplyPaging(page: 3, pageSize: int.MaxValue).ToList();

        // Assert
        Assert.That(page, Is.Empty);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageWithoutPageSize_WhenApplyPagingOnEnumerable_ThenReturnsAllRows()
    {
        // Arrange
        var rows = CreatePagingRows();

        // Act
        var page = rows.ApplyPaging(page: 2, pageSize: null).ToList();

        // Assert
        Assert.That(page.Select(x => x.Id), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageSizeWithoutPage_WhenApplyPagingOnEnumerable_ThenReturnsAllRows()
    {
        // Arrange
        var rows = CreatePagingRows();

        // Act
        var page = rows.ApplyPaging(page: null, pageSize: 2).ToList();

        // Assert
        Assert.That(page.Select(x => x.Id), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenPageSizeWithoutPage_WhenApplyPagingOnQueryable_ThenReturnsAllRows()
    {
        // Arrange
        var rows = CreatePagingRows().AsQueryable().OrderBy(x => x.Id);

        // Act
        var page = rows.ApplyPaging(page: null, pageSize: 2).ToList();

        // Assert
        Assert.That(page.Select(x => x.Id), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullEnumerable_WhenApplyPaging_ThenThrows()
    {
        // Arrange
        IEnumerable<TestEntity> rows = null!;

        // Act / Assert
        Assert.Throws<ArgumentNullException>(() => rows.ApplyPaging(page: 1, pageSize: 2));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullQueryable_WhenApplyPaging_ThenThrows()
    {
        // Arrange
        IOrderedQueryable<TestEntity> rows = null!;

        // Act / Assert
        Assert.Throws<ArgumentNullException>(() => rows.ApplyPaging(page: 1, pageSize: 2));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenOverflowingPageOffset_WhenHandle_ThenReturnsEmptyPageWithTotalCount()
    {
        // Arrange
        var query = new TestEntityPaginationQuery(
            65537,
            65536,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
            },
            null);

        var handler = new TestEntityPaginationQueryHandler(logger, _dbContext);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Data, Is.Empty);
        Assert.That(result.Count, Is.EqualTo(5));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenDescendingSort_WhenHandle_ThenReturnsSortedPage()
    {
        // Arrange
        var query = new TestEntityPaginationQuery(
            1,
            2,
            new[]
            {
                new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Desc }
            },
            null);

        var handler = new TestEntityPaginationQueryHandler(logger, _dbContext);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Data.First().Name, Is.EqualTo("Test 5"));
        Assert.That(result.Data.Last().Name, Is.EqualTo("Test 4"));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenJsonPropertyNameSort_WhenHandle_ThenReturnsSortedPage()
    {
        // Arrange
        var query = new TestEntityPaginationQuery(
            1,
            2,
            new[]
            {
                new SortingDto { SortPropertyName = "entityName", SortDirection = SortDirectionEnum.Desc }
            },
            null);

        var handler = new TestEntityPaginationQueryHandler(logger, _dbContext);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Data.First().Name, Is.EqualTo("Test 5"));
        Assert.That(result.Data.Last().Name, Is.EqualTo("Test 4"));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenNullPaging_WhenPaginate_ThenReturnsAllRowsWithTotalCount()
    {
        // Arrange
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var result = await _dbContext.TestEntities
            .AsNoTracking()
            .PaginateAsync(page: null, pageSize: null, sorting, CancellationToken.None);

        // Assert
        Assert.That(result.Data, Has.Count.EqualTo(5));
        Assert.That(result.Count, Is.EqualTo(5));
        Assert.That(result.Page, Is.Null);
        Assert.That(result.PageSize, Is.Null);
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenProjection_WhenPaginate_ThenPagesProjectedRows()
    {
        // Arrange
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var result = await _dbContext.TestEntities
            .AsNoTracking()
            .PaginateAsync(
                page: 2,
                pageSize: 2,
                entity => new NamedDto { Id = entity.Id, Name = entity.Name },
                sorting,
                CancellationToken.None);

        // Assert
        Assert.That(result.Count, Is.EqualTo(5));
        Assert.That(result.Data.Select(x => x.Name), Is.EqualTo(new[] { "Test 3", "Test 4" }));
        Assert.That(result.Page, Is.EqualTo(2));
        Assert.That(result.PageSize, Is.EqualTo(2));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public async Task GivenOverflowingPageOffset_WhenPaginateWithProjection_ThenReturnsEmptyWithTotalCount()
    {
        // Arrange
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var result = await _dbContext.TestEntities
            .AsNoTracking()
            .PaginateAsync(
                page: 65537,
                pageSize: 65536,
                entity => new NamedDto { Id = entity.Id, Name = entity.Name },
                sorting,
                CancellationToken.None);

        // Assert
        Assert.That(result.Data, Is.Empty);
        Assert.That(result.Count, Is.EqualTo(5));
    }

    private static TestEntity[] CreatePagingRows()
        => new[]
        {
            new TestEntity { Id = 1, Name = "Test 1" },
            new TestEntity { Id = 2, Name = "Test 2" },
            new TestEntity { Id = 3, Name = "Test 3" },
            new TestEntity { Id = 4, Name = "Test 4" },
            new TestEntity { Id = 5, Name = "Test 5" }
        };
}
