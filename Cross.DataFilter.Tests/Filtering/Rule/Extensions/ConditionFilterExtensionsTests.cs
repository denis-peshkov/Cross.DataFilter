namespace Cross.DataFilter.Tests.Filtering.Rule.Extensions;

[TestFixture]
public class ConditionFilterExtensionsTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenFlatProperty_WhenGetLambdaExpression_ThenReturnsMatchingRowsOnly()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "Ann",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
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
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Address.City",
            "Berlin",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
        var filtered = users.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnknownDottedSegment_WhenGetLambdaExpression_ThenThrows()
    {
        // Arrange
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Address.PostCode",
            "10115",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => ConditionFilterExtensions.GetLambdaExpression<User>(conditions));

        // Assert
        Assert.That(exception!.Message, Does.Contain("PostCode"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnknownFlatProperty_WhenGetLambdaExpression_ThenThrows()
    {
        // Arrange
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Missing",
            "x",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act / Assert
        Assert.Throws<InvalidOperationException>(
            () => ConditionFilterExtensions.GetLambdaExpression<User>(conditions));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEmptyAndNullNames_WhenIsEmpty_ThenReturnsNullAndEmptyNames()
    {
        // Arrange
        var users = CreateUsersWithEmptyNames().AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            string.Empty,
            LogicalOperatorEnum.And,
            OperatorEnum.IsEmpty,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
        var filtered = users.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new string?[] { "", null }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullValue_WhenIsEmpty_ThenDoesNotThrowAndReturnsEmptyNames()
    {
        // Arrange
        var users = CreateUsersWithEmptyNames().AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            null!,
            LogicalOperatorEnum.And,
            OperatorEnum.IsEmpty,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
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
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Count",
            string.Empty,
            LogicalOperatorEnum.And,
            OperatorEnum.IsEmpty,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<CountRow>(conditions);
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Count), Is.EquivalentTo(new int?[] { null }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullFilterFields_WhenGetLambdaExpression_ThenReturnsNull()
    {
        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(null!);

        // Assert
        Assert.That(lambda, Is.Null);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEmptyFilterFields_WhenGetLambdaExpression_ThenReturnsNull()
    {
        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(new());

        // Assert
        Assert.That(lambda, Is.Null);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenTwoAndConditions_WhenGetLambdaExpression_ThenReturnsIntersection()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "Ann",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());
        conditions = ConditionFilterExtensions.AddFilterCondition(
            "Address.City",
            "Berlin",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            conditions);

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
        var filtered = users.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenReferenceType_WhenIsEmpty_ThenReturnsNullValuesOnly()
    {
        // Arrange
        var users = new[]
        {
            new User { Name = "Ann", Address = new Address { City = "Berlin" } },
            new User { Name = "Bob", Address = null! },
        }.AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Address",
            string.Empty,
            LogicalOperatorEnum.And,
            OperatorEnum.IsEmpty,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
        var filtered = users.Where(lambda).ToList();

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Bob" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenOrConditions_WhenGetLambdaExpression_ThenReturnsUnionOfMatches()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "Ann",
            LogicalOperatorEnum.Or,
            OperatorEnum.Equal,
            new());
        conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "Bob",
            LogicalOperatorEnum.Or,
            OperatorEnum.Equal,
            conditions);

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
        var filtered = users.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann", "Bob" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenAndAndOrConditions_WhenGetLambdaExpression_ThenCombinesWithOrElse()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "Ann",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());
        conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "Bob",
            LogicalOperatorEnum.Or,
            OperatorEnum.Equal,
            conditions);

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
        var filtered = users.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann", "Bob" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenInvalidLogicalOperator_WhenGetLambdaExpression_ThenThrows()
    {
        // Arrange
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "Ann",
            (LogicalOperatorEnum)99,
            OperatorEnum.Equal,
            new());

        // Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ConditionFilterExtensions.GetLambdaExpression<User>(conditions));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenContainsCondition_WhenGetLambdaExpression_ThenReturnsMatchingNames()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "An",
            LogicalOperatorEnum.And,
            OperatorEnum.Contains,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
        var filtered = users.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNotContainsCondition_WhenGetLambdaExpression_ThenExcludesMatchingNames()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "An",
            LogicalOperatorEnum.And,
            OperatorEnum.NotContains,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<User>(conditions);
        var filtered = users.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Bob" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenContainsOnNonString_WhenGetLambdaExpression_ThenConvertsToString()
    {
        // Arrange
        var rows = new[]
        {
            new IdRow { Id = 12 },
            new IdRow { Id = 3 }
        }.AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Id",
            "1",
            LogicalOperatorEnum.And,
            OperatorEnum.Contains,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<IdRow>(conditions);
        var filtered = rows.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 12 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNotContainsOnNonString_WhenGetLambdaExpression_ThenConvertsToString()
    {
        // Arrange
        var rows = new[]
        {
            new IdRow { Id = 12 },
            new IdRow { Id = 3 }
        }.AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Id",
            "1",
            LogicalOperatorEnum.And,
            OperatorEnum.NotContains,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<IdRow>(conditions);
        var filtered = rows.Where(lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Id), Is.EquivalentTo(new[] { 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNonNullableInt_WhenIsEmpty_ThenReturnsNoRows()
    {
        // Arrange
        var rows = new[]
        {
            new IdRow { Id = 1 },
            new IdRow { Id = 0 }
        }.AsQueryable();
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Id",
            string.Empty,
            LogicalOperatorEnum.And,
            OperatorEnum.IsEmpty,
            new());

        // Act
        var lambda = ConditionFilterExtensions.GetLambdaExpression<IdRow>(conditions);
        var filtered = rows.Where(lambda).ToList();

        // Assert
        Assert.That(filtered, Is.Empty);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenComparisonConditions_WhenGetLambdaExpression_ThenFiltersByOperator()
    {
        // Arrange
        var rows = new[]
        {
            new IdRow { Id = 1 },
            new IdRow { Id = 2 },
            new IdRow { Id = 3 }
        }.AsQueryable();

        // Act
        var greaterThan = rows.Where(ConditionFilterExtensions.GetLambdaExpression<IdRow>(
            ConditionFilterExtensions.AddFilterCondition("Id", "2", LogicalOperatorEnum.And, OperatorEnum.GreaterThan, new())));
        var greaterThanOrEqual = rows.Where(ConditionFilterExtensions.GetLambdaExpression<IdRow>(
            ConditionFilterExtensions.AddFilterCondition("Id", "2", LogicalOperatorEnum.And, OperatorEnum.GreaterThanOrEqual, new())));
        var lessThan = rows.Where(ConditionFilterExtensions.GetLambdaExpression<IdRow>(
            ConditionFilterExtensions.AddFilterCondition("Id", "2", LogicalOperatorEnum.And, OperatorEnum.LessThan, new())));
        var lessThanOrEqual = rows.Where(ConditionFilterExtensions.GetLambdaExpression<IdRow>(
            ConditionFilterExtensions.AddFilterCondition("Id", "2", LogicalOperatorEnum.And, OperatorEnum.LessThanOrEqual, new())));
        var notEqual = rows.Where(ConditionFilterExtensions.GetLambdaExpression<IdRow>(
            ConditionFilterExtensions.AddFilterCondition("Id", "2", LogicalOperatorEnum.And, OperatorEnum.NotEqual, new())));

        // Assert
        Assert.That(greaterThan.Select(x => x.Id), Is.EquivalentTo(new[] { 3 }));
        Assert.That(greaterThanOrEqual.Select(x => x.Id), Is.EquivalentTo(new[] { 2, 3 }));
        Assert.That(lessThan.Select(x => x.Id), Is.EquivalentTo(new[] { 1 }));
        Assert.That(lessThanOrEqual.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 2 }));
        Assert.That(notEqual.Select(x => x.Id), Is.EquivalentTo(new[] { 1, 3 }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenUnconvertiblePropertyType_WhenGetLambdaExpression_ThenThrows()
    {
        // Arrange
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Value",
            "x",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());
        var row = new CustomValueRow { Value = new CustomValue { Code = "x" } };

        // Act / Assert
        Assert.That(row.Value.Code, Is.EqualTo("x"));
        Assert.Throws<NotSupportedException>(
            () => ConditionFilterExtensions.GetLambdaExpression<CustomValueRow>(conditions));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenBlankPropertyName_WhenGetLambdaExpression_ThenThrows()
    {
        // Arrange
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            " ",
            "Ann",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => ConditionFilterExtensions.GetLambdaExpression<User>(conditions));

        // Assert
        Assert.That(exception!.Message, Does.Contain("required"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEmptyPathSegment_WhenGetLambdaExpression_ThenThrows()
    {
        // Arrange
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Address.",
            "Berlin",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            new());

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => ConditionFilterExtensions.GetLambdaExpression<User>(conditions));

        // Assert
        Assert.That(exception!.Message, Does.Contain("empty segment"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullFilterFields_WhenAddFilterCondition_ThenCreatesList()
    {
        // Act
        var conditions = ConditionFilterExtensions.AddFilterCondition(
            "Name",
            "Ann",
            LogicalOperatorEnum.And,
            OperatorEnum.Equal,
            null!);

        // Assert
        Assert.That(conditions, Has.Count.EqualTo(1));
        Assert.That(conditions[0].propertyName, Is.EqualTo("Name"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenLambda_WhenAddRule_ThenFiltersQuery()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();
        Expression<Func<User, bool>> lambda = user => user.Name == "Ann";

        // Act
        var filtered = ConditionFilterExtensions.AddRule(users, lambda);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullLambda_WhenAddRule_ThenKeepsOriginalQuery()
    {
        // Arrange
        var users = CreateUsers().AsQueryable();

        // Act
        var filtered = ConditionFilterExtensions.AddRule(users, null!);

        // Assert
        Assert.That(filtered.Select(x => x.Name), Is.EquivalentTo(new[] { "Ann", "Bob" }));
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

    private sealed class IdRow
    {
        public int Id { get; set; }
    }

    private sealed class CustomValueRow
    {
        public CustomValue Value { get; set; }
    }

    private sealed class CustomValue
    {
        public string Code { get; set; }
    }

    private sealed class Address
    {
        public string City { get; set; }
    }
}
