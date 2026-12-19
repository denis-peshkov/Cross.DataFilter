namespace Cross.DataFilter.Tests;

[TestFixture]
public class OperandFilterExtensionsTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenFlatProperty_WhenGetLambdaExpression_ThenReturnsMatchingRowsOnly()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        var operands = OperandFilterExtensions.AddFilterOperand(
            "Name",
            "Ann",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act
        var lambda = OperandFilterExtensions.GetLambdaExpression<User>(operands);
        var filtered = users.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenDottedReferencePath_WhenGetLambdaExpression_ThenReturnsMatchingRowsOnly()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        var operands = OperandFilterExtensions.AddFilterOperand(
            "Address.City",
            "Berlin",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act
        var lambda = OperandFilterExtensions.GetLambdaExpression<User>(operands);
        var filtered = users.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnknownDottedSegment_WhenGetLambdaExpression_ThenThrows()
    {
        // Arrange
        var operands = OperandFilterExtensions.AddFilterOperand(
            "Address.PostCode",
            "10115",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => OperandFilterExtensions.GetLambdaExpression<User>(operands));

        // Assert
        Assert.That(exception!.Message, Does.Contain("PostCode"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnknownFlatProperty_WhenGetLambdaExpression_ThenThrows()
    {
        // Arrange
        var operands = OperandFilterExtensions.AddFilterOperand(
            "Missing",
            "x",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act / Assert
        Assert.Throws<InvalidOperationException>(
            () => OperandFilterExtensions.GetLambdaExpression<User>(operands));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEmptyAndNullNames_WhenIsEmpty_ThenReturnsNullAndEmptyNames()
    {
        // Arrange
        var users = CreateUsersWithEmptyNames().AsQueryable();
        var operands = OperandFilterExtensions.AddFilterOperand(
            "Name",
            string.Empty,
            LogicalOperatorEnum.And,
            OperatorEnum.IsEmpty,
            new());

        // Act
        var lambda = OperandFilterExtensions.GetLambdaExpression<User>(operands);
        var filtered = users.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new string?[] { "", null }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullOperandValue_WhenIsEmpty_ThenDoesNotThrowAndReturnsEmptyNames()
    {
        // Arrange
        var users = CreateUsersWithEmptyNames().AsQueryable();
        var operands = OperandFilterExtensions.AddFilterOperand(
            "Name",
            null!,
            LogicalOperatorEnum.And,
            OperatorEnum.IsEmpty,
            new());

        // Act
        var lambda = OperandFilterExtensions.GetLambdaExpression<User>(operands);
        var filtered = users.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new string?[] { "", null }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullableInt_WhenIsEmpty_ThenReturnsNullValuesOnly()
    {
        // Arrange
        var rows = new[]
        {
            new CountRow { Count = 5 },
            new CountRow { Count = 0 },
            new CountRow { Count = null }
        }.AsQueryable();
        var operands = OperandFilterExtensions.AddFilterOperand(
            "Count",
            string.Empty,
            LogicalOperatorEnum.And,
            OperatorEnum.IsEmpty,
            new());

        // Act
        var lambda = OperandFilterExtensions.GetLambdaExpression<CountRow>(operands);
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Count), Is.EquivalentTo(new int?[] { null }));
    }

    private static User[] CreateUsers()
    {
        return new[]
        {
            new User { Name = "Ann", Address = new Address { City = "Berlin" } },
            new User { Name = "Bob", Address = new Address { City = "Paris" } },
        };
    }

    private static User[] CreateUsersWithEmptyNames()
    {
        return new[]
        {
            new User { Name = "Ann", Address = new Address { City = "Berlin" } },
            new User { Name = "", Address = new Address { City = "Paris" } },
            new User { Name = null, Address = new Address { City = "Rome" } },
        };
    }

    private sealed class User
    {
        public string? Name { get; set; }

        public Address Address { get; set; }
    }

    private sealed class CountRow
    {
        public int? Count { get; set; }
    }

    private sealed class Address
    {
        public string City { get; set; }
    }
}
