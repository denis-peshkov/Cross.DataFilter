namespace Cross.DataFilter.Tests.Filtering.Rule.Extensions;

[TestFixture]
public class RemapFilterTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMatchingRemapLabel_WhenApplyFiltering_ThenReturnsMatchingIdsOnly()
    {
        // Arrange
        var orders = CreateOrders().AsQueryable();
        var filter = new OrderFilter { StatusName = "Paid-|-equal" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true, CreateRemapFields());

        // Assert
        Assert.That(filtered.Select(x => x.StatusId), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenMultipleMatchingRemapLabels_WhenApplyFiltering_ThenReturnsAllMatchingIds()
    {
        // Arrange
        var orders = CreateOrders().AsQueryable();
        var filter = new OrderFilter { StatusName = "d-|-endsWith" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true, CreateRemapFields());

        // Assert
        Assert.That(filtered.Select(x => x.StatusId), Is.EquivalentTo(new[] { 1, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnmatchedRemapLabel_WhenApplyFiltering_ThenReturnsNoRows()
    {
        // Arrange
        var orders = CreateOrders().AsQueryable();
        var filter = new OrderFilter { StatusName = "Archived-|-equal" };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true, CreateRemapFields());

        // Assert
        Assert.That(filtered, Is.Empty);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnknownMappedPath_WhenApplyFiltering_ThenReturnsNoRows()
    {
        // Arrange
        var orders = CreateOrders().AsQueryable();
        var filter = new OrderFilter { StatusName = "Paid-|-equal" };
        var remapFields = new[]
        {
            new RemapFieldDto
            {
                MappedPath = "Wrong_Path_To_StatusId",
                SourceFieldValue = "Paid",
                DestinationFieldValue = 1,
            },
        };

        // Act
        var filtered = orders.ApplyFiltering(filter, nestedFilter: true, remapFields);

        // Assert
        Assert.That(filtered, Is.Empty);
    }

    private static Order[] CreateOrders()
    {
        return new[]
        {
            new Order { StatusId = 1 },
            new Order { StatusId = 2 },
            new Order { StatusId = 3 },
        };
    }

    private static RemapFieldDto[] CreateRemapFields()
    {
        return new[]
        {
            new RemapFieldDto { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Paid", DestinationFieldValue = 1 },
            new RemapFieldDto { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Open", DestinationFieldValue = 2 },
            new RemapFieldDto { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Void", DestinationFieldValue = 3 },
        };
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
