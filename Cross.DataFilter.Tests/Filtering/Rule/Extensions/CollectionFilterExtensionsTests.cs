namespace Cross.DataFilter.Tests.Filtering.Rule.Extensions;

[TestFixture]
public class CollectionFilterExtensionsTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenIntList_WhenIn_ThenReturnsMatchingIds()
    {
        // Arrange
        var rows = CreateRows().AsQueryable();
        var lambda = CollectionFilterExtensions.In<IdRow>(new List<int> { 1, 3 }, "row", "Id");

        // Act
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEmptyIntList_WhenIn_ThenReturnsAllRows()
    {
        // Arrange
        var rows = CreateRows().AsQueryable();
        var lambda = CollectionFilterExtensions.In<IdRow>(new List<int>(), "row", "Id");

        // Act
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered, Has.Count.EqualTo(3));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullIntList_WhenIn_ThenReturnsAllRows()
    {
        // Arrange
        var rows = CreateRows().AsQueryable();
        var lambda = CollectionFilterExtensions.In<IdRow>(null!, "row", "Id");

        // Act
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered, Has.Count.EqualTo(3));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullableIntList_WhenIn_ThenReturnsMatchingScores()
    {
        // Arrange
        var rows = CreateRows().AsQueryable();
        var lambda = CollectionFilterExtensions.In<IdRow>(new List<int?> { 10, null }, "row", "Score");

        // Act
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullNullableIntList_WhenIn_ThenReturnsAllRows()
    {
        // Arrange
        var rows = CreateRows().AsQueryable();
        var lambda = CollectionFilterExtensions.In<IdRow>(null!, "row", "Score");

        // Act
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered, Has.Count.EqualTo(3));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEmptyNullableIntList_WhenIn_ThenReturnsAllRows()
    {
        // Arrange
        var rows = CreateRows().AsQueryable();
        var lambda = CollectionFilterExtensions.In<IdRow>(new List<int?>(), "row", "Score");

        // Act
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered, Has.Count.EqualTo(3));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMissingProperty_WhenIn_ThenThrows()
    {
        // Act / Assert
        Assert.Throws<ArgumentException>(
            () => CollectionFilterExtensions.In<IdRow>(new List<int> { 1 }, "row", "Missing"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenCollectionPredicate_WhenAny_ThenReturnsMatchingRows()
    {
        // Arrange
        var rows = new[]
        {
            new OrderRow { Id = 1, Lines = new List<Line> { new() { Sku = "SKU-1" } } },
            new OrderRow { Id = 2, Lines = new List<Line> { new() { Sku = "SKU-2" } } },
        }.AsQueryable();
        Expression<Func<Line, bool>> predicate = line => line.Sku == "SKU-1";
        var lambda = CollectionFilterExtensions.Any<OrderRow, Line>(predicate, "row", "Lines");

        // Act
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMissingProperty_WhenAny_ThenThrows()
    {
        // Arrange
        Expression<Func<Line, bool>> predicate = line => line.Sku == "SKU-1";

        // Act / Assert
        Assert.Throws<ArgumentException>(
            () => CollectionFilterExtensions.Any<OrderRow, Line>(predicate, "row", "Missing"));
    }

    private static IdRow[] CreateRows()
        => new[]
        {
            new IdRow { Id = 1, Score = 10 },
            new IdRow { Id = 2, Score = 20 },
            new IdRow { Id = 3, Score = null },
        };

    private sealed class IdRow
    {
        public int Id { get; set; }

        public int? Score { get; set; }
    }

    private sealed class Line
    {
        public string? Sku { get; set; }
    }

    private sealed class OrderRow
    {
        public int Id { get; set; }

        public List<Line>? Lines { get; set; }
    }
}
