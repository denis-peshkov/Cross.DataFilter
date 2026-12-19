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

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNestedSortPath_WhenApplyOrdering_ThenSortsByNestedProperty()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "Customer.Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Customer!.Name), Is.EqualTo(new[] { "Ann", "Zed" }));
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 2, 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNestedSortPathDifferentCase_WhenApplyOrdering_ThenSortsByNestedProperty()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "customer.name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Customer!.Name), Is.EqualTo(new[] { "Ann", "Zed" }));
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 2, 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNestedJsonPropertyNamePath_WhenApplyOrdering_ThenSortsByNestedProperty()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "buyer.fullName", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Customer!.Name), Is.EqualTo(new[] { "Ann", "Zed" }));
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 2, 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnknownNestedSortSegment_WhenApplyOrdering_ThenThrows()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "Customer.Missing", SortDirection = SortDirectionEnum.Asc }
        };

        // Act / Assert
        Assert.Throws<NotSupportedException>(() => rows.ApplyOrdering(sorting).ToList());
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNestedClassWithSortAttribute_WhenApplyOrdering_ThenKeepsExistingNestedClassSort()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "Customer", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Customer!.Name), Is.EqualTo(new[] { "Ann", "Zed" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenRequiredSortOnId_WhenClientSortsByName_ThenAppendsIdAfterEqualNames()
    {
        // Arrange
        var rows = CreateRequiredSortRows();
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => $"{x.Name}:{x.Id}"), Is.EqualTo(new[] { "Ann:2", "Ann:1", "Bob:3" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenRequiredSortOnId_WhenClientSortsByNameDifferentCase_ThenAppendsIdAfterEqualNames()
    {
        // Arrange
        var rows = CreateRequiredSortRows();
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => $"{x.Name}:{x.Id}"), Is.EqualTo(new[] { "Ann:2", "Ann:1", "Bob:3" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenRequiredSortOnIdDescending_WhenSortingIsEmpty_ThenAppliesRequiredSort()
    {
        // Arrange
        var rows = CreateRequiredSortRows();

        // Act
        var ordered = rows.ApplyOrdering(Array.Empty<SortingDto>()).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 3, 2, 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenRequiredSortOnId_WhenClientAlreadySortsById_ThenKeepsClientDirection()
    {
        // Arrange
        var rows = CreateRequiredSortRows();
        var sorting = new[]
        {
            new SortingDto { SortColumnName = "Id", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplyOrdering(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSortByUnknownLeafSegment_WhenApplyOrdering_ThenThrowsMissingSegment()
    {
        // Arrange
        var rows = new[]
        {
            new SortByUnknownLeafRow
            {
                Id = 1,
                Name = "Zed",
                Customer = new NestedCustomer { Name = "Ann" }
            }
        };

        // Act
        var exception = Assert.Throws<NotSupportedException>(() => rows.ApplyOrdering().ToList());

        // Assert
        Assert.That(exception!.Message, Does.Contain("Missing"));
        Assert.That(exception.Message, Does.Contain("Customer.Missing"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSortByUnknownRootSegment_WhenApplyOrdering_ThenThrowsAndDoesNotSortByLaterSegment()
    {
        // Arrange
        var rows = new[]
        {
            new SortByUnknownRootRow
            {
                Id = 1,
                Name = "Zed",
                Customer = new NestedCustomer { Name = "Ann" }
            },
            new SortByUnknownRootRow
            {
                Id = 2,
                Name = "Ann",
                Customer = new NestedCustomer { Name = "Zed" }
            }
        };

        // Act
        var exception = Assert.Throws<NotSupportedException>(() => rows.ApplyOrdering().ToList());

        // Assert
        Assert.That(exception!.Message, Does.Contain("Missing"));
        Assert.That(exception.Message, Does.Contain("Missing.Name"));
    }

    private static RequiredSortRow[] CreateRequiredSortRows()
        => new[]
        {
            new RequiredSortRow { Id = 2, Name = "Ann" },
            new RequiredSortRow { Id = 1, Name = "Ann" },
            new RequiredSortRow { Id = 3, Name = "Bob" }
        };

    private static NestedSortRow[] CreateNestedRows()
        => new[]
        {
            new NestedSortRow
            {
                Id = 1,
                Name = "Ann",
                Customer = new NestedCustomer { Name = "Zed" }
            },
            new NestedSortRow
            {
                Id = 2,
                Name = "Zed",
                Customer = new NestedCustomer { Name = "Ann" }
            }
        };

    private sealed class SortRow
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    private sealed class NestedSortRow
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        [JsonPropertyName("buyer")]
        public NestedCustomer? Customer { get; set; }
    }

    private sealed class NestedCustomer
    {
        [Sort]
        [JsonPropertyName("fullName")]
        public string? Name { get; set; }
    }

    private sealed class RequiredSortRow
    {
        [RequiredSort(SortDirectionEnum.Desc)]
        public int Id { get; set; }

        public string? Name { get; set; }
    }

    private sealed class SortByUnknownLeafRow
    {
        [Sort]
        [SortBy("Customer.Missing")]
        public int Id { get; set; }

        public string? Name { get; set; }

        public NestedCustomer? Customer { get; set; }
    }

    private sealed class SortByUnknownRootRow
    {
        [Sort]
        [SortBy("Missing.Name")]
        public int Id { get; set; }

        public string? Name { get; set; }

        public NestedCustomer? Customer { get; set; }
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
