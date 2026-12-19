namespace Cross.DataFilter.Tests;

[TestFixture]
public class OrderingExtensionsTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullStringKey_WhenApplyOrderingOnEnumerable_ThenDoesNotThrowAndKeepsAllRows()
    {
        // Arrange
        var rows = new[]
        {
            new SortRow { Id = 1, Name = "Beta" },
            new SortRow { Id = 2, Name = null },
            new SortRow { Id = 3, Name = "alpha" }
        };
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered, Has.Count.EqualTo(3));
        Assert.That(ordered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2, 3 }));
        Assert.That(
            ordered.Where(x => x.Name != null).Select(x => x.Name),
            Is.EqualTo(new[] { "alpha", "Beta" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMixedCaseStringKeys_WhenApplyOrderingOnEnumerable_ThenSortsCaseInsensitively()
    {
        // Arrange
        var rows = new[]
        {
            new SortRow { Id = 1, Name = "Beta" },
            new SortRow { Id = 2, Name = "alpha" },
            new SortRow { Id = 3, Name = "Gamma" }
        };
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Name), Is.EqualTo(new[] { "alpha", "Beta", "Gamma" }));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public void GivenNullStringKey_WhenApplyOrderingOnEfQuery_ThenDoesNotThrowAndKeepsAllRows()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<SortRowDbContext>()
            .UseInMemoryDatabase(nameof(GivenNullStringKey_WhenApplyOrderingOnEfQuery_ThenDoesNotThrowAndKeepsAllRows))
            .Options;

        using var dbContext = new SortRowDbContext(options);
        dbContext.Rows.AddRange(
            new SortRow { Id = 1, Name = "Beta" },
            new SortRow { Id = 2, Name = null },
            new SortRow { Id = 3, Name = "alpha" });
        dbContext.SaveChanges();

        var sorting = new[]
        {
            new SortingDto { SortColumnName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = dbContext.Rows.AsNoTracking().ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered, Has.Count.EqualTo(3));
        Assert.That(ordered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2, 3 }));
        Assert.That(
            ordered.Where(x => x.Name != null).Select(x => x.Name),
            Is.EqualTo(new[] { "alpha", "Beta" }));
    }

    private sealed class SortRow
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    private sealed class SortRowDbContext : DbContext
    {
        public SortRowDbContext(DbContextOptions<SortRowDbContext> options)
            : base(options)
        {
        }

        public DbSet<SortRow> Rows { get; set; }
    }
}
