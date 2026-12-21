namespace Cross.DataFilter.Filtering.Rule.Helpers;

public static class ExpressionHelper
{
    public static readonly Dictionary<LogicalOperatorEnum, Func<Expression, Expression, Expression>> LogicalOperators = new()
    {
        { LogicalOperatorEnum.And, Expression.AndAlso },
        { LogicalOperatorEnum.Or, Expression.OrElse },
    };

    public static readonly Dictionary<OperatorEnum, Func<Expression, Expression, Expression>> Operators = new()
    {
        { OperatorEnum.Equal, Expression.Equal },
        { OperatorEnum.NotEqual, Expression.NotEqual },
        { OperatorEnum.GreaterThan, Expression.GreaterThan },
        { OperatorEnum.LessThan, Expression.LessThan },
        { OperatorEnum.GreaterThanOrEqual, Expression.GreaterThanOrEqual },
        { OperatorEnum.LessThanOrEqual, Expression.LessThanOrEqual },
        { OperatorEnum.Contains, (left, right) => Expression.Call(left, typeof(string).GetMethod("Contains", new[] { typeof(string) }), right) },
        { OperatorEnum.NotContains, (left, right) => Expression.Not(Expression.Call(left, typeof(string).GetMethod("Contains", new[] { typeof(string) }), right)) }
    };

    public static readonly Dictionary<Type, Func<object, object>> Converters = new()
    {
        { typeof(int), value => Convert.ToInt32(value) },
        { typeof(int?), value => Convert.ToInt32(value) },
        { typeof(double), value => Convert.ToDouble(value) },
        { typeof(double?), value=> Convert.ToDouble(value) },
        { typeof(bool), value => Convert.ToBoolean(value) },
    };
}
