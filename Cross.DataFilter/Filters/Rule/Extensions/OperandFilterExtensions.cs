namespace Cross.DataFilter.Filters.Rule.Extensions;

public static class OperandFilterExtensions
{
    private const string PROPERTY_TYPE_NAME = "Nullable`1";

    public static ICollection<FilterFieldDto> AddFilterField(List<FilterFieldDto> advancedFilterFields, IEnumerable<PropertyInfo> propertyInfos, string entityName, IReadOnlyCollection<(string FieldName, IReadOnlyCollection<string> Values)> fieldValues)
    {
        advancedFilterFields ??= new List<FilterFieldDto>();

        var fields = fieldValues.Select(x => x.FieldName).ToArray();

        var result = propertyInfos
            .Where(x=> fields.Contains(x.Name))
            .Select(propertyInfo => new FilterFieldDto
            {
                Name = string.IsNullOrEmpty(entityName) ? propertyInfo.Name : entityName + "." + propertyInfo.Name,
                Type = propertyInfo.PropertyType.Name == PROPERTY_TYPE_NAME ? Nullable.GetUnderlyingType(propertyInfo.PropertyType)?.Name : propertyInfo.PropertyType.Name,
                Values = fieldValues.FirstOrDefault(x => x.FieldName == propertyInfo.Name).Values
            })
            .ToList();

        advancedFilterFields.AddRange(result);

        // Возвращение результата.
        return advancedFilterFields;
    }

    public static Expression<Func<TEntity, bool>> IntContains<TEntity>(object fieldValue, string parameterName, string propertyName)
    {
        var propertyInfo = typeof(TEntity).GetProperty(propertyName);
        if (propertyInfo is null)
        {
            throw new ArgumentException($"Property with name {propertyName} not exist.");
        }

        var parameterExpression = Expression.Parameter(typeof(TEntity), parameterName);

        var memberExpression = Expression.MakeMemberAccess(parameterExpression, propertyInfo);

        MethodInfo containsInList;
        if (propertyInfo.PropertyType.Name == PROPERTY_TYPE_NAME)
        {
            var list = (List<int?>)fieldValue;

            if (list == null || list.Count == 0)
                return x => true;

            containsInList = typeof(List<int?>).GetMethod("Contains", new[] { typeof(int?) });
        }
        else
        {
            var list = (List<int>)fieldValue;

            if (list == null || list.Count == 0)
                return x => true;

            containsInList = typeof(List<int>).GetMethod("Contains", new[] { typeof(int) });
        }

        if (containsInList is null)
        {
            throw new ArgumentException();
        }

        var bodyContains = Expression.Call(Expression.Constant(fieldValue), containsInList, memberExpression);

        return Expression.Lambda<Func<TEntity, bool>>(bodyContains, parameterExpression);
    }

    public static Expression<Func<TEntity, bool>> Any<TEntity, T2>(object fieldValue, string parameterName, string propertyName)
    {
        var propertyInfo = typeof(TEntity).GetProperty(propertyName);
        if (propertyInfo is null)
        {
            throw new ArgumentException($"Property with name {propertyName} not exist.");
        }

        var parameterExpression = Expression.Parameter(typeof(TEntity), parameterName);

        var memberExpression = Expression.MakeMemberAccess(parameterExpression, propertyInfo);

        var lambda = (Expression<Func<T2, bool>>) fieldValue;
        var anyMethod = typeof(Enumerable).GetMethods(BindingFlags.Static | BindingFlags.Public)
            .First(m => m.Name == "Any" && m.GetParameters().Length == 2).MakeGenericMethod(typeof(T2));

        var body = Expression.Call(anyMethod, memberExpression, lambda);

        return Expression.Lambda<Func<TEntity, bool>>(body, parameterExpression);
    }

    public static Expression<Func<TEntity, bool>> GetLambdaExpression<TEntity>(List<(string PropertyName, string PropertyValue, LogicalOperatorEnum LogicalOperator, OperatorEnum OperandOperator)> filterFields)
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
                        ? BuildExpression<TEntity>(parameterExpression, item.PropertyName, item.PropertyValue, item.OperandOperator)
                        : ExpressionHelper.LogicalOperators[item.LogicalOperator](valueExpressionAnd, BuildExpression<TEntity>(parameterExpression, item.PropertyName, item.PropertyValue, item.OperandOperator));
                    break;
                case LogicalOperatorEnum.Or:
                    valueExpressionOr = valueExpressionOr == null
                        ? BuildExpression<TEntity>(parameterExpression, item.PropertyName, item.PropertyValue, item.OperandOperator)
                        : ExpressionHelper.LogicalOperators[item.LogicalOperator](valueExpressionOr, BuildExpression<TEntity>(parameterExpression, item.PropertyName, item.PropertyValue, item.OperandOperator));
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

    public static List<(string propertyName, string propertyValue, LogicalOperatorEnum logicalOperator, OperatorEnum operandOperator)> AddCollectionFilterFields(
        string propertyName,
        string propertyValue,
        LogicalOperatorEnum logicalOperator,
        OperatorEnum operandOperator,
        List<(string propertyName, string propertyValue, LogicalOperatorEnum logicalOperator, OperatorEnum operandOperator)> filterFields)
    {
        filterFields ??= new List<(string propertyName, string propertyValue, LogicalOperatorEnum logicalOperator, OperatorEnum operandOperator)>();

        filterFields.Add((propertyName, propertyValue, logicalOperator, operandOperator));

        return filterFields;
    }

    public static IQueryable<TEntity> AddRule<TEntity>(IQueryable<TEntity> query, Expression<Func<TEntity,bool>> lambda)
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

    private static Expression BuildExpression<TEntity>(ParameterExpression parameterExpression, string propertyName, string propertyValue, OperatorEnum operandOperator)
    {
        Expression expression;
        var propertyInfo = typeof(TEntity).GetProperty(propertyName);
        if (propertyInfo is null)
        {
            return null;
        }

        var left = Expression.MakeMemberAccess(parameterExpression, propertyInfo);
        var right = Expression.Constant(propertyValue, propertyValue.GetType());

        var methodName = Enum.GetName(operandOperator);

        if (methodName != "Contains" && methodName != "NotContains")
        {
            var value = ConvertToPropertyInfoType(left.Type, propertyValue);
            expression = ExpressionHelper.Operators[operandOperator](left, value);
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
}
