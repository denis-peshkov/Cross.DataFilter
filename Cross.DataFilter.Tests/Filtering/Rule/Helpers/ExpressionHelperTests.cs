namespace Cross.DataFilter.Tests.Filtering.Rule.Helpers;

[TestFixture]
public class ExpressionHelperTests
{
    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenContainsOperators_WhenInvoke_ThenMatchStringValues()
    {
        // Arrange
        var parameter = Expression.Parameter(typeof(string), "value");
        var constant = Expression.Constant("An");
        var contains = Expression.Lambda<Func<string, bool>>(
            ExpressionHelper.Operators[OperatorEnum.Contains](parameter, constant),
            parameter).Compile();
        var notContains = Expression.Lambda<Func<string, bool>>(
            ExpressionHelper.Operators[OperatorEnum.NotContains](parameter, constant),
            parameter).Compile();

        // Act / Assert
        Assert.That(contains("Ann"), Is.True);
        Assert.That(contains("Bob"), Is.False);
        Assert.That(notContains("Ann"), Is.False);
        Assert.That(notContains("Bob"), Is.True);
    }

    [Test]
    [Category(TestCategory.UNIT)]
    public void GivenConverters_WhenConvert_ThenReturnsTypedValues()
    {
        // Act / Assert
        Assert.That(ExpressionHelper.Converters[typeof(int)]("12"), Is.EqualTo(12));
        Assert.That(ExpressionHelper.Converters[typeof(int?)]("12"), Is.EqualTo(12));
        Assert.That(ExpressionHelper.Converters[typeof(double)]("1.5"), Is.EqualTo(1.5d));
        Assert.That(ExpressionHelper.Converters[typeof(double?)]("1.5"), Is.EqualTo(1.5d));
        Assert.That(ExpressionHelper.Converters[typeof(bool)]("true"), Is.EqualTo(true));
    }
}
