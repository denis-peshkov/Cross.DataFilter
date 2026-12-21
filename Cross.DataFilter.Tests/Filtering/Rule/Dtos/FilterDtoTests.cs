namespace Cross.DataFilter.Tests.Filtering.Rule.Dtos;

[TestFixture]
public class FilterDtoTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenFilterFieldDto_WhenSetProperties_ThenGettersReturnAssignedValues()
    {
        // Arrange
        var dto = new FilterFieldDto
        {
            Name = "Name",
            Type = nameof(String),
            Values = new[] { "Ann" },
            Translation = "Name",
        };

        // Act / Assert
        Assert.That(dto.Name, Is.EqualTo("Name"));
        Assert.That(dto.Type, Is.EqualTo(nameof(String)));
        Assert.That(dto.Values, Is.EquivalentTo(new[] { "Ann" }));
        Assert.That(dto.Translation, Is.EqualTo("Name"));
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenFilterConditionDto_WhenSetProperties_ThenGettersReturnAssignedValues()
    {
        // Arrange
        var dto = new FilterConditionDto
        {
            LogicalOperator = "And",
            Name = "Name",
            Operator = "equal",
            Value = "Ann",
        };

        // Act / Assert
        Assert.That(dto.LogicalOperator, Is.EqualTo("And"));
        Assert.That(dto.Name, Is.EqualTo("Name"));
        Assert.That(dto.Operator, Is.EqualTo("equal"));
        Assert.That(dto.Value, Is.EqualTo("Ann"));
    }
}
