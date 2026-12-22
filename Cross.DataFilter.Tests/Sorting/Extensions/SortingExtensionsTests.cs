namespace Cross.DataFilter.Tests.Sorting.Extensions;

[TestFixture]
public class SortingExtensionsTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullStringKey_WhenApplySortingOnEnumerable_ThenDoesNotThrowAndKeepsAllRows()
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
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered, Has.Count.EqualTo(3));
        Assert.That(ordered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2, 3 }));
        Assert.That(
            ordered.Where(x => x.Name != null).Select(x => x.Name),
            Is.EqualTo(new[] { "alpha", "Beta" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMixedCaseStringKeys_WhenApplySortingOnEnumerable_ThenSortsCaseInsensitively()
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
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Name), Is.EqualTo(new[] { "alpha", "Beta", "Gamma" }));
    }

    [Test]
    [Category(TestCategory.INTEGRATION)]
    public void GivenNullStringKey_WhenApplySortingOnEfQuery_ThenDoesNotThrowAndKeepsAllRows()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<SortRowDbContext>()
            .UseInMemoryDatabase(nameof(GivenNullStringKey_WhenApplySortingOnEfQuery_ThenDoesNotThrowAndKeepsAllRows))
            .Options;

        using var dbContext = new SortRowDbContext(options);
        dbContext.Rows.AddRange(
            new SortRow { Id = 1, Name = "Beta" },
            new SortRow { Id = 2, Name = null },
            new SortRow { Id = 3, Name = "alpha" });
        dbContext.SaveChanges();

        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = dbContext.Rows.AsNoTracking().ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered, Has.Count.EqualTo(3));
        Assert.That(ordered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2, 3 }));
        Assert.That(
            ordered.Where(x => x.Name != null).Select(x => x.Name),
            Is.EqualTo(new[] { "alpha", "Beta" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNestedSortPath_WhenApplySorting_ThenSortsByNestedProperty()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Customer.Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Customer!.Name), Is.EqualTo(new[] { "Ann", "Zed" }));
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 2, 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNestedSortPathDifferentCase_WhenApplySorting_ThenSortsByNestedProperty()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "customer.name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Customer!.Name), Is.EqualTo(new[] { "Ann", "Zed" }));
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 2, 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNestedJsonPropertyNamePath_WhenApplySorting_ThenSortsByNestedProperty()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "buyer.fullName", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Customer!.Name), Is.EqualTo(new[] { "Ann", "Zed" }));
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 2, 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullNestedNavigation_WhenApplySorting_ThenDoesNotThrowAndKeepsAllRows()
    {
        // Arrange
        var rows = new[]
        {
            new NestedSortRow
            {
                Id = 1,
                Customer = new NestedCustomer { Name = "Zed" }
            },
            new NestedSortRow
            {
                Id = 2,
                Customer = null
            },
            new NestedSortRow
            {
                Id = 3,
                Customer = new NestedCustomer { Name = "Ann" }
            }
        };
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Customer.Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered, Has.Count.EqualTo(3));
        Assert.That(ordered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2, 3 }));
        Assert.That(
            ordered.Where(x => x.Customer != null).Select(x => x.Customer!.Name),
            Is.EqualTo(new[] { "Ann", "Zed" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullNestedNavigation_WhenSortingNestedClass_ThenDoesNotThrowAndKeepsAllRows()
    {
        // Arrange
        var rows = new[]
        {
            new NestedSortRow
            {
                Id = 1,
                Customer = new NestedCustomer { Name = "Zed" }
            },
            new NestedSortRow
            {
                Id = 2,
                Customer = null
            },
            new NestedSortRow
            {
                Id = 3,
                Customer = new NestedCustomer { Name = "Ann" }
            }
        };
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Customer", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered, Has.Count.EqualTo(3));
        Assert.That(ordered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2, 3 }));
        Assert.That(
            ordered.Where(x => x.Customer != null).Select(x => x.Customer!.Name),
            Is.EqualTo(new[] { "Ann", "Zed" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullNestedNavigation_WhenSortingValueTypeLeaf_ThenDoesNotThrowAndKeepsAllRows()
    {
        // Arrange
        var rows = new[]
        {
            new NestedScoreRow { Id = 1, Customer = new NestedScoreCustomer { Score = 30 } },
            new NestedScoreRow { Id = 2, Customer = null },
            new NestedScoreRow { Id = 3, Customer = new NestedScoreCustomer { Score = 10 } }
        };
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Customer.Score", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered, Has.Count.EqualTo(3));
        Assert.That(ordered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2, 3 }));
        Assert.That(
            ordered.Where(x => x.Customer != null).Select(x => x.Customer!.Score),
            Is.EqualTo(new[] { 10, 30 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnknownNestedSortSegment_WhenApplySorting_ThenThrows()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Customer.Missing", SortDirection = SortDirectionEnum.Asc }
        };

        // Act / Assert
        Assert.Throws<NotSupportedException>(() => rows.ApplySorting(sorting).ToList());
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNestedClassWithDefaultSortAttribute_WhenApplySorting_ThenKeepsExistingNestedClassSort()
    {
        // Arrange
        var rows = CreateNestedRows();
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Customer", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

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
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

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
            new SortingDto { SortPropertyName = "name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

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
        var ordered = rows.ApplySorting(Array.Empty<SortingDto>()).ToList();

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
            new SortingDto { SortPropertyName = "Id", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSortByUnknownLeafSegment_WhenApplySorting_ThenThrowsMissingSegment()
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
        var exception = Assert.Throws<NotSupportedException>(() => rows.ApplySorting().ToList());

        // Assert
        Assert.That(exception!.Message, Does.Contain("Missing"));
        Assert.That(exception.Message, Does.Contain("Customer.Missing"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSortByUnknownRootSegment_WhenApplySorting_ThenThrowsAndDoesNotSortByLaterSegment()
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
        var exception = Assert.Throws<NotSupportedException>(() => rows.ApplySorting().ToList());

        // Assert
        Assert.That(exception!.Message, Does.Contain("Missing"));
        Assert.That(exception.Message, Does.Contain("Missing.Name"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullSorting_WhenApplySorting_ThenUsesIdFallback()
    {
        // Arrange
        var rows = new[]
        {
            new SortRow { Id = 2, Name = "Beta" },
            new SortRow { Id = 1, Name = "Alpha" }
        };

        // Act
        var ordered = rows.AsQueryable().ApplySorting(null).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 1, 2 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNoDefaultSortAttributesAndId_WhenSortingIsEmpty_ThenSortsByIdAscending()
    {
        // Arrange
        var rows = new[]
        {
            new SortRow { Id = 3, Name = "C" },
            new SortRow { Id = 1, Name = "A" },
            new SortRow { Id = 2, Name = "B" }
        };

        // Act
        var ordered = rows.ApplySorting(Array.Empty<SortingDto>()).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Id), Is.EqualTo(new[] { 1, 2, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNoIdProperty_WhenSortingIsEmpty_ThenKeepsOriginalOrder()
    {
        // Arrange
        var rows = new[]
        {
            new NoIdRow { Name = "Zed" },
            new NoIdRow { Name = "Ann" }
        };

        // Act
        var ordered = rows.ApplySorting(Array.Empty<SortingDto>()).ToList();

        // Assert
        Assert.That(ordered.Select(x => x.Name), Is.EqualTo(new[] { "Zed", "Ann" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNoSortProperty_WhenApplySorting_ThenThrows()
    {
        // Arrange
        var rows = new[] { new NoSortRow { Id = 1, Secret = "x" } };
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Secret", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var exception = Assert.Throws<ArgumentException>(() => rows.ApplySorting(sorting).ToList());

        // Assert
        Assert.That(exception!.Message, Does.Contain("Secret"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEmptySortPropertyName_WhenApplySorting_ThenThrows()
    {
        // Arrange
        var rows = new[] { new SortRow { Id = 1, Name = "Ann" } };
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "", SortDirection = SortDirectionEnum.Asc }
        };

        // Act / Assert
        Assert.Throws<NotSupportedException>(() => rows.ApplySorting(sorting).ToList());
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenTwoDescendingSorts_WhenApplySorting_ThenUsesThenByDescending()
    {
        // Arrange
        var rows = new[]
        {
            new SortRow { Id = 1, Name = "Ann" },
            new SortRow { Id = 2, Name = "Ann" },
            new SortRow { Id = 3, Name = "Bob" }
        };
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Desc },
            new SortingDto { SortPropertyName = "Id", SortDirection = SortDirectionEnum.Desc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => $"{x.Name}:{x.Id}"), Is.EqualTo(new[] { "Bob:3", "Ann:2", "Ann:1" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenDefaultSortOnName_WhenSortingIsEmptyAndNamesRepeat_ThenAppendsIdAscending()
    {
        // Arrange
        var rows = new[]
        {
            new DefaultSortNameRow { Id = 2, Name = "Ann" },
            new DefaultSortNameRow { Id = 1, Name = "Ann" },
            new DefaultSortNameRow { Id = 3, Name = "Bob" }
        };

        // Act
        var ordered = rows.ApplySorting(Array.Empty<SortingDto>()).ToList();

        // Assert
        Assert.That(ordered.Select(x => $"{x.Name}:{x.Id}"), Is.EqualTo(new[] { "Ann:1", "Ann:2", "Bob:3" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenClientSortByName_WhenNamesRepeatAndIdExists_ThenAppendsIdAscending()
    {
        // Arrange
        var rows = new[]
        {
            new SortRow { Id = 2, Name = "Ann" },
            new SortRow { Id = 1, Name = "Ann" },
            new SortRow { Id = 3, Name = "Bob" }
        };
        var sorting = new[]
        {
            new SortingDto { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc }
        };

        // Act
        var ordered = rows.ApplySorting(sorting).ToList();

        // Assert
        Assert.That(ordered.Select(x => $"{x.Name}:{x.Id}"), Is.EqualTo(new[] { "Ann:1", "Ann:2", "Bob:3" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSortByMultipleNames_WhenApplySorting_ThenSortsByEachName()
    {
        // Arrange
        var rows = new[]
        {
            new SortByMultiRow { Id = 2, Name = "Ann" },
            new SortByMultiRow { Id = 1, Name = "Ann" },
            new SortByMultiRow { Id = 3, Name = "Bob" }
        };

        // Act
        var ordered = rows.ApplySorting().ToList();

        // Assert
        Assert.That(ordered.Select(x => $"{x.Name}:{x.Id}"), Is.EqualTo(new[] { "Ann:1", "Ann:2", "Bob:3" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenSortByEmptyName_WhenApplySorting_ThenThrows()
    {
        // Arrange
        var rows = new[] { new SortByEmptyRow { Id = 1 } };

        // Act / Assert
        Assert.Throws<NotSupportedException>(() => rows.ApplySorting().ToList());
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

    private sealed class DefaultSortNameRow
    {
        public int Id { get; set; }

        [DefaultSort]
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
        [DefaultSort]
        [JsonPropertyName("fullName")]
        public string? Name { get; set; }
    }

    private sealed class NestedScoreRow
    {
        public int Id { get; set; }

        public NestedScoreCustomer? Customer { get; set; }
    }

    private sealed class NestedScoreCustomer
    {
        public int Score { get; set; }
    }

    private sealed class RequiredSortRow
    {
        [RequiredSort(SortDirectionEnum.Desc)]
        public int Id { get; set; }

        public string? Name { get; set; }
    }

    private sealed class SortByUnknownLeafRow
    {
        [DefaultSort]
        [SortBy("Customer.Missing")]
        public int Id { get; set; }

        public string? Name { get; set; }

        public NestedCustomer? Customer { get; set; }
    }

    private sealed class NoIdRow
    {
        public string? Name { get; set; }
    }

    private sealed class NoSortRow
    {
        public int Id { get; set; }

        [NoSort]
        public string Secret { get; set; }
    }

    private sealed class SortByMultiRow
    {
        [DefaultSort]
        [SortBy("Name", "Id")]
        public int Id { get; set; }

        public string? Name { get; set; }
    }

    private sealed class SortByEmptyRow
    {
        [DefaultSort]
        [SortBy("")]
        public int Id { get; set; }
    }

    private sealed class SortByUnknownRootRow
    {
        [DefaultSort]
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
