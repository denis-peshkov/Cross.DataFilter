namespace Cross.DataFilter.Tests.Filtering.Rule.Extensions;

[TestFixture]
public class NestedFilterTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenListCollectionPath_WhenApplyNestedFilter_ThenReturnsMatchingOrders()
    {
        // Arrange
        var orders = CreateListOrders().AsQueryable();
        var filter = new ListOrderFilter { LineSku = "SKU-1-|-equal" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenArrayCollectionPath_WhenApplyNestedFilter_ThenReturnsMatchingOrders()
    {
        // Arrange
        var orders = CreateArrayOrders().AsQueryable();
        var filter = new ArrayOrderFilter { LineSku = "SKU-1-|-equal" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenReferencePath_WhenApplyNestedFilter_ThenReturnsMatchingOrders()
    {
        // Arrange
        var orders = CreateListOrders().AsQueryable();
        var filter = new ListOrderFilter { CustomerName = "Ann-|-equal" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 1 }));
    }

    private static ListOrder[] CreateListOrders()
        => new[]
        {
            new ListOrder
            {
                Id = 1,
                Customer = new Customer { Name = "Ann" },
                Lines = new List<Line> { new() { Sku = "SKU-1" } }
            },
            new ListOrder
            {
                Id = 2,
                Customer = new Customer { Name = "Bob" },
                Lines = new List<Line> { new() { Sku = "SKU-2" } }
            }
        };

    private static ArrayOrder[] CreateArrayOrders()
        => new[]
        {
            new ArrayOrder
            {
                Id = 1,
                Lines = new[] { new Line { Sku = "SKU-1" } }
            },
            new ArrayOrder
            {
                Id = 2,
                Lines = new[] { new Line { Sku = "SKU-2" } }
            }
        };

    private sealed class Line
    {
        public string? Sku { get; set; }
    }

    private sealed class Customer
    {
        public string? Name { get; set; }
    }

    private sealed class ListOrder
    {
        public int Id { get; set; }

        public Customer? Customer { get; set; }

        public List<Line>? Lines { get; set; }
    }

    private sealed class ArrayOrder
    {
        public int Id { get; set; }

        public Line[]? Lines { get; set; }
    }

    private sealed class ListOrderFilter
    {
        [NestedPathMapping("Customer_Name")]
        public string? CustomerName { get; set; }

        [NestedPathMapping("Lines_Sku")]
        public string? LineSku { get; set; }
    }

    private sealed class ArrayOrderFilter
    {
        [NestedPathMapping("Lines_Sku")]
        public string? LineSku { get; set; }
    }
}
