namespace Cross.DataFilter.Tests.Filtering.Rule.Helpers;

[TestFixture]
public class FilterRuleHelperTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNotContainsRule_WhenApplyFiltering_ThenExcludesMatchingNames()
    {
        // Arrange
        var rows = CreateNameRows().AsQueryable();
        var filter = new NameFilter { Name = "Al-|-notContains" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Beta" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNotEqualRule_WhenApplyFiltering_ThenExcludesMatchingName()
    {
        // Arrange
        var rows = CreateNameRows().AsQueryable();
        var filter = new NameFilter { Name = "Alpha-|-notEqual" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Beta", "Alphabet" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenStartsWithRule_WhenApplyFiltering_ThenReturnsMatchingNames()
    {
        // Arrange
        var rows = CreateNameRows().AsQueryable();
        var filter = new NameFilter { Name = "Al-|-startsWith" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Alpha", "Alphabet" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEndsWithRule_WhenApplyFiltering_ThenReturnsMatchingNames()
    {
        // Arrange
        var rows = CreateNameRows().AsQueryable();
        var filter = new NameFilter { Name = "a-|-endsWith" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Alpha", "Beta" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenContainsOnNonString_WhenApplyFiltering_ThenConvertsToString()
    {
        // Arrange
        var rows = CreateIdRows().AsQueryable();
        var filter = new IdFilter { Id = "1-|-contains" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 10 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenGreaterThanRule_WhenApplyFiltering_ThenReturnsGreaterIds()
    {
        // Arrange
        var rows = CreateIdRows().AsQueryable();
        var filter = new IdFilter { Id = "2-|-greaterThan" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 3, 10 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenLessThanRule_WhenApplyFiltering_ThenReturnsSmallerIds()
    {
        // Arrange
        var rows = CreateIdRows().AsQueryable();
        var filter = new IdFilter { Id = "2-|-lessThan" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenInRangeRule_WhenApplyFiltering_ThenReturnsIdsInsideRange()
    {
        // Arrange
        var rows = CreateIdRows().AsQueryable();
        var filter = new IdFilter { Id = "1_3-|-inRange" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEmptyInRangeValue_WhenApplyFiltering_ThenThrows()
    {
        // Arrange
        var rows = CreateIdRows().AsQueryable();
        var filter = new IdFilter { Id = "-|-inRange" };

        // Act / Assert
        Assert.Throws<ArgumentNullException>(() => rows.ApplyFiltering(filter).ToList());
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnconvertiblePropertyType_WhenApplyFiltering_ThenThrows()
    {
        // Arrange
        var row = new CustomValueRow { Value = new CustomValue() };
        var rows = new[] { row }.AsQueryable();
        var filter = new CustomValueFilter { Value = "x-|-equal" };

        // Act / Assert
        Assert.That(row.Value.Code, Is.EqualTo("x"));
        Assert.Throws<NotSupportedException>(() => rows.ApplyFiltering(filter).ToList());
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenGreaterThanOrEqualRule_WhenApplyFiltering_ThenReturnsGreaterOrEqualIds()
    {
        // Arrange
        var rows = CreateIdRows().AsQueryable();
        var filter = new IdFilter { Id = "2-|-greaterThanOrEqual" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 2, 3, 10 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenLessThanOrEqualRule_WhenApplyFiltering_ThenReturnsLessOrEqualIds()
    {
        // Arrange
        var rows = CreateIdRows().AsQueryable();
        var filter = new IdFilter { Id = "2-|-lessThanOrEqual" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenOperatorWordInValue_WhenApplyFiltering_ThenUsesRuleToken()
    {
        // Arrange
        // The value contains "contains"; the rule token after FILTER_SEPARATOR is equal.
        var rows = CreateNameRows().AsQueryable();
        var filter = new NameFilter { Name = "contains-|-equal" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.Empty);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenContainsNamedRow_WhenApplyEqualRule_ThenMatchesExactName()
    {
        // Arrange
        var rows = new[]
        {
            new NameRow { Name = "contains" },
            new NameRow { Name = "contains-me" },
            new NameRow { Name = "Alpha" },
        }.AsQueryable();
        var filter = new NameFilter { Name = "contains-|-equal" };

        // Act
        var filtered = rows.ApplyFiltering(filter);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "contains" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEnumerableCollectionPath_WhenApplyNestedFilter_ThenReturnsMatchingOrders()
    {
        // Arrange
        var orders = CreateEnumerableOrders().AsQueryable();
        var filter = new EnumerableOrderFilter { LineSku = "SKU-1-|-equal" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnknownNestedProperty_WhenApplyNestedFilter_ThenThrows()
    {
        // Arrange
        var orders = CreateEnumerableOrders().AsQueryable();
        var missingFilter = new MissingNestedFilter { LineSku = "x-|-equal" };

        // Act / Assert
        Assert.Throws<InvalidOperationException>(
            () => orders.ApplyFiltering(missingFilter, nestedFilter: true).ToList());
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenStringPropertyPath_WhenApplyNestedFilter_ThenDoesNotTreatStringAsCollection()
    {
        // Arrange
        var rows = new[]
        {
            new NameLengthRow { Name = "Ann" },
            new NameLengthRow { Name = "Bob" },
        }.AsQueryable();
        var filter = new NameLengthFilter { NameLength = "3-|-equal" };

        // Act
        var filtered = rows.ApplyFiltering(filter, nestedFilter: true);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann", "Bob" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenCollectionWithoutElementType_WhenApplyNestedFilter_ThenThrows()
    {
        // Arrange
        var orders = new[]
        {
            new WeirdOrder { Id = 1, Lines = new WeirdBag(new Line { Sku = "SKU-1" }) },
        }.AsQueryable();
        var filter = new WeirdOrderFilter { LineSku = "SKU-1-|-equal" };

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => orders.ApplyFiltering(filter, nestedFilter: true).ToList());

        // Assert
        Assert.That(exception!.Message, Does.Contain("no element type"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenContainsRemap_WhenApplyFiltering_ThenReturnsMatchingIds()
    {
        // Arrange
        var orders = CreateOrders().AsQueryable();
        var filter = new OrderFilter { StatusName = "ai-|-contains" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true, CreateRemapFields());

        // Assert
        Assert.That(filtered.Select(x => x.StatusId), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNotContainsRemap_WhenApplyFiltering_ThenReturnsNonMatchingIds()
    {
        // Arrange
        var orders = CreateOrders().AsQueryable();
        var filter = new OrderFilter { StatusName = "ai-|-notContains" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true, CreateRemapFields());

        // Assert
        Assert.That(filtered.Select(x => x.StatusId), Is.EquivalentTo(new[] { 2, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNotEqualRemap_WhenApplyFiltering_ThenReturnsNonMatchingIds()
    {
        // Arrange
        var orders = CreateOrders().AsQueryable();
        var filter = new OrderFilter { StatusName = "Paid-|-notEqual" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true, CreateRemapFields());

        // Assert
        Assert.That(filtered.Select(x => x.StatusId), Is.EquivalentTo(new[] { 2, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenStartsWithRemap_WhenApplyFiltering_ThenReturnsMatchingIds()
    {
        // Arrange
        var orders = CreateOrders().AsQueryable();
        var filter = new OrderFilter { StatusName = "Pa-|-startsWith" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true, CreateRemapFields());

        // Assert
        Assert.That(filtered.Select(x => x.StatusId), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenFilterOperators_WhenReadComparisonValues_ThenReturnProtocolTokens()
    {
        // Act / Assert
        Assert.That(FilterOperators.EQUAL, Is.EqualTo("equal"));
        Assert.That(FilterOperators.NOT_EQUAL, Is.EqualTo("notEqual"));
        Assert.That(FilterOperators.GREATER_THAN, Is.EqualTo("greaterThan"));
        Assert.That(FilterOperators.GREATER_THAN_OR_EQUAL, Is.EqualTo("greaterThanOrEqual"));
        Assert.That(FilterOperators.LESS_THAN, Is.EqualTo("lessThan"));
        Assert.That(FilterOperators.LESS_THAN_OR_EQUAL, Is.EqualTo("lessThanOrEqual"));
        Assert.That(FilterOperators.IN_RANGE, Is.EqualTo("inRange"));
    }

    private static NameRow[] CreateNameRows()
        => new[]
        {
            new NameRow { Name = "Alpha" },
            new NameRow { Name = "Beta" },
            new NameRow { Name = "Alphabet" },
        };

    private static IdRow[] CreateIdRows()
        => new[]
        {
            new IdRow { Id = 1 },
            new IdRow { Id = 2 },
            new IdRow { Id = 3 },
            new IdRow { Id = 10 },
        };

    private static EnumerableOrder[] CreateEnumerableOrders()
        => new[]
        {
            new EnumerableOrder
            {
                Id = 1,
                Lines = new List<Line> { new() { Sku = "SKU-1" } },
            },
            new EnumerableOrder
            {
                Id = 2,
                Lines = new List<Line> { new() { Sku = "SKU-2" } },
            },
        };

    private static Order[] CreateOrders()
        => new[]
        {
            new Order { StatusId = 1 },
            new Order { StatusId = 2 },
            new Order { StatusId = 3 },
        };

    private static RemapFieldDto[] CreateRemapFields()
        => new[]
        {
            new RemapFieldDto { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Paid", DestinationFieldValue = 1 },
            new RemapFieldDto { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Open", DestinationFieldValue = 2 },
            new RemapFieldDto { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Void", DestinationFieldValue = 3 },
        };

    private sealed class NameRow
    {
        public string Name { get; set; }
    }

    private sealed class NameFilter
    {
        public string Name { get; set; }
    }

    private sealed class IdRow
    {
        public int Id { get; set; }
    }

    private sealed class IdFilter
    {
        public string Id { get; set; }
    }

    private sealed class CustomValue
    {
        public string Code { get; } = "x";
    }

    private sealed class CustomValueRow
    {
        public CustomValue Value { get; set; }
    }

    private sealed class CustomValueFilter
    {
        public string Value { get; set; }
    }

    private sealed class Line
    {
        public string? Sku { get; set; }
    }

    private sealed class EnumerableOrder
    {
        public int Id { get; set; }

        public IEnumerable<Line>? Lines { get; set; }
    }

    private sealed class EnumerableOrderFilter
    {
        [NestedPathMapping("Lines_Sku")]
        public string? LineSku { get; set; }
    }

    private sealed class MissingNestedFilter
    {
        [NestedPathMapping("Lines_Missing")]
        public string? LineSku { get; set; }
    }

    private sealed class NameLengthRow
    {
        public string Name { get; set; }
    }

    private sealed class NameLengthFilter
    {
        [NestedPathMapping("Name_Length")]
        public string? NameLength { get; set; }
    }

    private sealed class WeirdBag : IEnumerable
    {
        private readonly Line[] _lines;

        public WeirdBag(params Line[] lines)
        {
            _lines = lines;
        }

        public IEnumerator GetEnumerator()
            => _lines.GetEnumerator();
    }

    private sealed class WeirdOrder
    {
        public int Id { get; set; }

        public WeirdBag? Lines { get; set; }
    }

    private sealed class WeirdOrderFilter
    {
        [NestedPathMapping("Lines_Sku")]
        public string? LineSku { get; set; }
    }

    private sealed class Order
    {
        public int StatusId { get; set; }
    }

    private sealed class OrderFilter
    {
        [NestedPathMapping("Statuses_Name_To_StatusId")]
        public string StatusName { get; set; }
    }
}
