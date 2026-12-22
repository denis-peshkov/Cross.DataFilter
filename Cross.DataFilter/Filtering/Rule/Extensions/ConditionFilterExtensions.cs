namespace Cross.DataFilter.Filtering.Rule.Extensions;

public static class ConditionFilterExtensions
{
    public static Expression<Func<TEntity, bool>> GetLambdaExpression<TEntity>(List<(string PropertyName, string PropertyValue, LogicalOperatorEnum LogicalOperator, OperatorEnum ComparisonOperator)> filterFields)
    {
        Expression valueExpressionAnd = null;
        Expression valueExpressionOr = null;

        if (filterFields == null || filterFields.Count == 0)
        {
            return null;
        }

        var parameterExpression = Expression.Parameter(typeof(TEntity), "parameterExpression");

        foreach (var item in filterFields)
        {
            switch (item.LogicalOperator)
            {
                case LogicalOperatorEnum.And:
                    valueExpressionAnd = valueExpressionAnd == null
                        ? BuildExpression(parameterExpression, item.PropertyName, item.PropertyValue, item.ComparisonOperator)
                        : ExpressionHelper.LogicalOperators[item.LogicalOperator](valueExpressionAnd, BuildExpression(parameterExpression, item.PropertyName, item.PropertyValue, item.ComparisonOperator));
                    break;
                case LogicalOperatorEnum.Or:
                    valueExpressionOr = valueExpressionOr == null
                        ? BuildExpression(parameterExpression, item.PropertyName, item.PropertyValue, item.ComparisonOperator)
                        : ExpressionHelper.LogicalOperators[item.LogicalOperator](valueExpressionOr, BuildExpression(parameterExpression, item.PropertyName, item.PropertyValue, item.ComparisonOperator));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        if (valueExpressionAnd == null && valueExpressionOr == null)
        {
            return null;
        }

        Expression expression;

        if (valueExpressionAnd == null)
        {
            expression = valueExpressionOr;
        }
        else if (valueExpressionOr == null)
        {
            expression = valueExpressionAnd;
        }
        else
        {
            expression = Expression.OrElse(valueExpressionAnd, valueExpressionOr);
        }

        var lambda = Expression.Lambda<Func<TEntity, bool>>(expression, parameterExpression);

        return lambda;
    }

    public static List<(string propertyName, string propertyValue, LogicalOperatorEnum logicalOperator, OperatorEnum comparisonOperator)> AddFilterCondition(
        string propertyName,
        string propertyValue,
        LogicalOperatorEnum logicalOperator,
        OperatorEnum comparisonOperator,
        List<(string propertyName, string propertyValue, LogicalOperatorEnum logicalOperator, OperatorEnum comparisonOperator)> filterFields)
    {
        filterFields ??= new List<(string propertyName, string propertyValue, LogicalOperatorEnum logicalOperator, OperatorEnum comparisonOperator)>();

        filterFields.Add((propertyName, propertyValue, logicalOperator, comparisonOperator));

        return filterFields;
    }

    public static IQueryable<TEntity> AddRule<TEntity>(IQueryable<TEntity> query, Expression<Func<TEntity, bool>> lambda)
    {
        if (lambda != null)
        {
            query = query.Where(lambda);
        }

        return query;
    }

    private static UnaryExpression ConvertToPropertyInfoType(Type propertyType, string propertyValue)
    {
        // Получаем преобразователь типа для типа свойства.
        var converter = TypeDescriptor.GetConverter(propertyType);

        // Проверяем, может ли он преобразовать строку в тип свойства.
        if (!converter.CanConvertFrom(typeof(string)))
        {
            throw new NotSupportedException();
        }

        // Выполняем преобразование (которое вернет значение свойства как object.
        var propertyValueReal = converter.ConvertFromInvariantString(propertyValue);
        var c = Expression.Constant(propertyValueReal);

        // Создаем выражение приведения для преобразования значения свойства из objectв тип свойства.
        var valueExpression = Expression.Convert(c, propertyType);

        // Возвращаем выражение.
        return valueExpression;
    }

    private static MethodCallExpression ConvertToPropertyValueType(Expression constantExpression, Expression memberExpression, Type propertyType, string methodName)
    {
        // Если тип свойства не string, то преобразовываем его в string и затем вызываем метод, в противном случае просто вызываем метод.
        MethodCallExpression containsMethodExp;
        if (propertyType != typeof(string))
        {
            var convertedExpression = Expression.Call(memberExpression, typeof(object).GetMethod("ToString") ?? throw new InvalidOperationException());
            containsMethodExp = Expression.Call(convertedExpression, methodName, null, constantExpression);
        }
        else
        {
            containsMethodExp = Expression.Call(memberExpression, methodName, null, constantExpression);
        }

        // Возвращаем выражение.
        return containsMethodExp;
    }

    private static Expression BuildExpression(ParameterExpression parameterExpression, string propertyName, string propertyValue, OperatorEnum comparisonOperator)
    {
        Expression expression;
        var left = ResolveMember(parameterExpression, propertyName);

        // IsEmpty ignores the comparison value, including null, and must not convert it.
        if (comparisonOperator == OperatorEnum.IsEmpty)
        {
            return BuildIsEmptyExpression(left);
        }

        var right = Expression.Constant(propertyValue, propertyValue.GetType());

        var methodName = Enum.GetName(comparisonOperator);

        if (methodName != "Contains" && methodName != "NotContains")
        {
            var value = ConvertToPropertyInfoType(left.Type, propertyValue);
            expression = ExpressionHelper.Operators[comparisonOperator](left, value);
        }
        else
        {
            expression = methodName == "NotContains"
                ? Expression.Not(ConvertToPropertyValueType(right, left, left.Type, "Contains"))
                : ConvertToPropertyValueType(right, left, left.Type, methodName);
        }

        // Возвращаем запрос.
        return expression;
    }

    private static Expression BuildIsEmptyExpression(Expression left)
    {
        if (left.Type == typeof(string))
        {
            var isNull = Expression.Equal(left, Expression.Constant(null, typeof(string)));
            var isEmpty = Expression.Equal(left, Expression.Constant(string.Empty));
            return Expression.OrElse(isNull, isEmpty);
        }

        // Reference types and Nullable<T> are empty when null. Non-nullable values never match.
        if (!left.Type.IsValueType || Nullable.GetUnderlyingType(left.Type) != null)
        {
            return Expression.Equal(left, Expression.Constant(null, left.Type));
        }

        return Expression.Constant(false);
    }

    private static Expression ResolveMember(Expression parameterExpression, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            throw new InvalidOperationException("Filter property name is required.");
        }

        // AddFilterField emits Entity.Property; walk each dotted segment instead of a root-only lookup.
        Expression member = parameterExpression;
        var currentType = parameterExpression.Type;
        foreach (var segment in propertyName.Split('.'))
        {
            if (string.IsNullOrEmpty(segment))
            {
                throw new InvalidOperationException($"Filter property path '{propertyName}' contains an empty segment.");
            }

            var propertyInfo = currentType.GetProperty(segment);
            if (propertyInfo is null)
            {
                throw new InvalidOperationException($"Property '{segment}' was not found on '{currentType.Name}' while resolving filter path '{propertyName}'.");
            }

            member = Expression.MakeMemberAccess(member, propertyInfo);
            currentType = propertyInfo.PropertyType;
        }

        return member;
    }
}
