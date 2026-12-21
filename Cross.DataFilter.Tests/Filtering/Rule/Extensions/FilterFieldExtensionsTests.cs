namespace Cross.DataFilter.Tests.Filtering.Rule.Extensions;

[TestFixture]
public class FilterFieldExtensionsTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullFilterFields_WhenAddFilterField_ThenCreatesList()
    {
        // Arrange
        var propertyInfos = typeof(FieldRow).GetProperties();
        var fieldValues = new (string FieldName, IReadOnlyCollection<string> Values)[]
        {
            ("Name", new[] { "Ann" }),
        };
        var row = new FieldRow { Name = "Ann", Count = 5 };

        // Act
        var result = FilterFieldExtensions.AddFilterField(null!, propertyInfos, string.Empty, fieldValues).ToList();

        // Assert
        Assert.That(row.Name, Is.EqualTo("Ann"));
        Assert.That(row.Count, Is.EqualTo(5));
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Name"));
        Assert.That(result[0].Type, Is.EqualTo(nameof(String)));
        Assert.That(result[0].Values, Is.EquivalentTo(new[] { "Ann" }));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullEntityName_WhenAddFilterField_ThenUsesPropertyName()
    {
        // Arrange
        var propertyInfos = typeof(FieldRow).GetProperties();
        var fieldValues = new (string FieldName, IReadOnlyCollection<string> Values)[]
        {
            ("Name", new[] { "Ann" }),
        };
        var row = new FieldRow { Name = "Ann", Count = 5 };

        // Act
        var result = FilterFieldExtensions.AddFilterField(new List<FilterFieldDto>(), propertyInfos, null!, fieldValues).ToList();

        // Assert
        Assert.That(row.Name, Is.EqualTo("Ann"));
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Name"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenEntityName_WhenAddFilterField_ThenPrefixesName()
    {
        // Arrange
        var propertyInfos = typeof(FieldRow).GetProperties();
        var fieldValues = new (string FieldName, IReadOnlyCollection<string> Values)[]
        {
            ("Name", new[] { "Ann" }),
        };
        var filterFields = new List<FilterFieldDto>
        {
            new()
            {
                Name = "Existing",
                Type = nameof(Int32),
                Values = Array.Empty<string>(),
                Translation = "existing",
            },
        };

        // Act
        var result = FilterFieldExtensions.AddFilterField(filterFields, propertyInfos, "User", fieldValues).ToList();

        // Assert
        Assert.That(result, Has.Count.EqualTo(2));
        Assert.That(result[1].Name, Is.EqualTo("User.Name"));
        Assert.That(result[0].Translation, Is.EqualTo("existing"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenNullableProperty_WhenAddFilterField_ThenUsesUnderlyingTypeName()
    {
        // Arrange
        var propertyInfos = typeof(FieldRow).GetProperties();
        var fieldValues = new (string FieldName, IReadOnlyCollection<string> Values)[]
        {
            ("Count", new[] { "5" }),
        };

        // Act
        var result = FilterFieldExtensions.AddFilterField(new List<FilterFieldDto>(), propertyInfos, string.Empty, fieldValues).ToList();

        // Assert
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Name, Is.EqualTo("Count"));
        Assert.That(result[0].Type, Is.EqualTo(nameof(Int32)));
    }

    private sealed class FieldRow
    {
        public string Name { get; set; }

        public int? Count { get; set; }
    }
}
