namespace Cross.DataFilter.Filtering.Rule.Helpers;

public static class FilterRuleHelper
{
    public static IQueryable<TEntity> RuleProcessing<TEntity>(IQueryable<TEntity> query, string propertyName, string propertyValue, string condition)
    {
        var queryResult = query;
        var propertyInfo = typeof(TEntity).GetProperty(propertyName);
        if (propertyInfo is not null)
        {
            var parameterExpression = Expression.Parameter(typeof(TEntity), "parameterExpression");

            var left = Expression.MakeMemberAccess(parameterExpression, propertyInfo);
            var right = Expression.Constant(propertyValue, propertyValue.GetType());

            var expression = BuildExpression(condition, propertyValue, left, right);
            var lambda = Expression.Lambda<Func<TEntity, bool>>(expression, parameterExpression);

            queryResult = query.Where(lambda);
        }

        // Возвращаем запрос.
        return queryResult;
    }

    public static IQueryable<TEntity> RuleNestedPathProcessing<TEntity>(IQueryable<TEntity> query, string[] propertyNames,  string propertyValue, string condition)
    {
        var parameterExpression = Expression.Parameter(typeof(TEntity), "parameterExpression");
        var expression = GetNavigationPropertyExpression(parameterExpression, propertyValue, condition, propertyNames);

        parameterExpression = Expression.Parameter(typeof(TEntity), "parameterExpression");
        var lambda = Expression.Lambda<Func<TEntity, bool>>(Expression.Invoke(expression, parameterExpression), parameterExpression);

        var queryResult = query.Where(lambda);

        // Возвращаем запрос.
        return queryResult;
    }

    public static IQueryable<TEntity> RuleRemapProcessing<TEntity>(IQueryable<TEntity> query,  IEnumerable<RemapFieldDto> collectionRemap, string propertyName, string propertyValue, string condition)
    {
        var queryResult = query;
        var propertyInfo = typeof(TEntity).GetProperty(propertyName);
        if (propertyInfo is not null)
        {
            var parameterExpression = Expression.Parameter(typeof(TEntity), "parameterExpression");

            var left = Expression.MakeMemberAccess(parameterExpression, propertyInfo);

            var propertiesValues = BuildRemapExpression(collectionRemap, condition, propertyValue).Select(x => x.DestinationFieldValue.ToString()).ToArray();

            // No matching labels means the column filter matched nothing; do not skip Where.
            if (propertiesValues.Length == 0)
            {
                queryResult = query.Where(_ => false);
            }
            else
            {
                Expression expression = null;
                foreach (var propertyValueItem in propertiesValues)
                {
                    var right = Expression.Constant(propertyValueItem, propertyValueItem.GetType());
                    expression = BuildExpression(FilterOperators.EQUAL, propertyValueItem, left, right, expression);
                }

                if (expression != null)
                {
                    var lambda = Expression.Lambda<Func<TEntity, bool>>(expression, parameterExpression);
                    queryResult = query.Where(lambda);
                }
            }
        }

        // Возвращаем запрос.
        return queryResult;
    }

    #region Private Methods

    private static Expression BuildExpression<TValue>(string methodName, TValue value, MemberExpression left, ConstantExpression right, Expression expression = null)
    {
        var operatorToken = ResolveOperatorToken(methodName);
        if (operatorToken == FilterOperators.CONTAINS)
        {
            expression = ConvertToPropertyValueType(right, left, left.Type, "Contains");
        }
        else if (operatorToken == FilterOperators.NOT_CONTAINS)
        {
            expression = Expression.Not(ConvertToPropertyValueType(right, left, left.Type, "Contains"));
        }
        else if (operatorToken == FilterOperators.EQUAL)
        {
            var rightValue = ConvertToPropertyInfoType(left.Type, value as string);
            var equalExpression = Expression.Equal(left, rightValue);
            // Remap folds several destination ids; keep the previous predicate instead of replacing it.
            expression = expression == null
                ? equalExpression
                : Expression.OrElse(expression, equalExpression);
        }
        else if (operatorToken == FilterOperators.NOT_EQUAL)
        {
            var rightValue = ConvertToPropertyInfoType(left.Type, value as string);
            expression = Expression.NotEqual(left, rightValue);
        }
        else if (operatorToken == FilterOperators.STARTS_WITH)
        {
            expression = ConvertToPropertyValueType(right, left, left.Type, "StartsWith");
        }
        else if (operatorToken == FilterOperators.ENDS_WITH)
        {
            expression = ConvertToPropertyValueType(right, left, left.Type, "EndsWith");
        }
        else if (operatorToken == FilterOperators.GREATER_THAN)
        {
            var rightValue = ConvertToPropertyInfoType(left.Type, value as string);
            expression = Expression.GreaterThan(left, rightValue);
        }
        else if (operatorToken == FilterOperators.GREATER_THAN_OR_EQUAL)
        {
            var rightValue = ConvertToPropertyInfoType(left.Type, value as string);
            expression = Expression.GreaterThanOrEqual(left, rightValue);
        }
        else if (operatorToken == FilterOperators.LESS_THAN)
        {
            var rightValue = ConvertToPropertyInfoType(left.Type, value as string);
            expression = Expression.LessThan(left, rightValue);
        }
        else if (operatorToken == FilterOperators.LESS_THAN_OR_EQUAL)
        {
            var rightValue = ConvertToPropertyInfoType(left.Type, value as string);
            expression = Expression.LessThanOrEqual(left, rightValue);
        }
        else if (operatorToken == FilterOperators.IN_RANGE)
        {
            var valueProcessing = value as string;
            if (!string.IsNullOrEmpty(valueProcessing))
            {
                var greaterThanOrEqualAndLessThanOrEqual =  valueProcessing.Split("_");
                var greaterThanOrEqual = greaterThanOrEqualAndLessThanOrEqual[0];
                var lessThanOrEqual = greaterThanOrEqualAndLessThanOrEqual[1];

                var greaterThanOrEqualValueExpression = ConvertToPropertyInfoType(left.Type, greaterThanOrEqual);
                var lessThanOrEqualValueExpression = ConvertToPropertyInfoType(left.Type, lessThanOrEqual);

                var greaterThanOrEqualExpression = Expression.GreaterThanOrEqual(left, greaterThanOrEqualValueExpression);
                var lessThanOrEqualExpression = Expression.LessThanOrEqual(left, lessThanOrEqualValueExpression);

                expression = Expression.AndAlso(greaterThanOrEqualExpression, lessThanOrEqualExpression);
            }
        }

        return expression;
    }

    private static IEnumerable<RemapFieldDto> BuildRemapExpression(IEnumerable<RemapFieldDto> collectionRemap, string condition, string value)
    {
        var operatorToken = ResolveOperatorToken(condition);
        if (operatorToken == FilterOperators.CONTAINS)
        {
            collectionRemap = collectionRemap.Where(x => x.SourceFieldValue.Contains(value));
        }
        else if (operatorToken == FilterOperators.NOT_CONTAINS)
        {
            collectionRemap = collectionRemap.Where(x => !x.SourceFieldValue.Contains(value));
        }
        else if (operatorToken == FilterOperators.EQUAL)
        {
            collectionRemap = collectionRemap.Where(x => x.SourceFieldValue.Equals(value));
        }
        else if (operatorToken == FilterOperators.NOT_EQUAL)
        {
            collectionRemap = collectionRemap.Where(x => !x.SourceFieldValue.Equals(value));
        }
        else if (operatorToken == FilterOperators.STARTS_WITH)
        {
            collectionRemap = collectionRemap.Where(x => x.SourceFieldValue.StartsWith(value));
        }
        else if (operatorToken == FilterOperators.ENDS_WITH)
        {
            collectionRemap = collectionRemap.Where(x => x.SourceFieldValue.EndsWith(value));
        }

        return collectionRemap;
    }

    // Protocol cells are value-|-rule; remap equality also passes a bare operator token.
    private static string ResolveOperatorToken(string condition)
    {
        var separatorIndex = condition.IndexOf(FilterProtocol.FILTER_SEPARATOR, StringComparison.Ordinal);
        if (separatorIndex < 0)
        {
            return condition;
        }

        return condition.Substring(separatorIndex + FilterProtocol.FILTER_SEPARATOR.Length);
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

        // Создаем выражение приведения для преобразования значения свойства из object в тип свойства.
        var valueExpression = Expression.Convert(c, propertyType);

        // Возвращаем выражение.
        return valueExpression;
    }

    private static Expression GetNavigationPropertyExpression<TValue>(Expression parameter, TValue value, string methodName, params string[] properties)
    {
        Expression resultExpression;
        Expression navigationPropertyPredicate;
        Type childType = null;

        if (properties.Length > 1)
        {
            // Построение пути.
            parameter = Expression.Property(parameter, properties[0]);
            var isCollection = IsCollectionType(parameter.Type);

            // Если это коллекция, нам позже нужно будет использовать предикат в вызове выражения метода (MethodExpressionCall).
            Expression childParameter;
            if (isCollection)
            {
                childType = GetCollectionElementType(parameter.Type);
                childParameter = Expression.Parameter(childType, childType.Name);
            }
            else
            {
                childParameter = parameter;
            }

            // Пропустить текущее свойство и рекурсивно получить выражение свойства навигации.
            var innerProperties = properties.Skip(1).ToArray();
            navigationPropertyPredicate = GetNavigationPropertyExpression(childParameter, value, methodName, innerProperties);
            if (isCollection)
            {
                // Создание вызова MethodExpressionCall.
                var anyMethod = typeof(Enumerable).GetMethods().Single(m => m.Name == "Any" && m.GetParameters().Length == 2);
                anyMethod = anyMethod.MakeGenericMethod(childType);
                navigationPropertyPredicate = Expression.Call(anyMethod, parameter, navigationPropertyPredicate);
                resultExpression = MakeLambda(parameter, navigationPropertyPredicate);
            }
            else
            {
                resultExpression = navigationPropertyPredicate;
            }
        }
        else
        {
            // Прежде из ACLAttribute.
            var childProperty = parameter.Type.GetProperty(properties[0]);
            var left = Expression.Property(parameter, childProperty ?? throw new InvalidOperationException());
            var right = Expression.Constant(value, typeof(TValue));

            navigationPropertyPredicate = BuildExpression(methodName, value, left, right);

            resultExpression = MakeLambda(parameter, navigationPropertyPredicate);
        }

        return resultExpression;
    }

    private static bool IsCollectionType(Type type)
        => type != typeof(string) && typeof(IEnumerable).IsAssignableFrom(type);

    private static Type GetCollectionElementType(Type collectionType)
    {
        // Arrays implement IEnumerable but have no generic arguments.
        if (collectionType.IsArray)
        {
            return collectionType.GetElementType()
                ?? throw new InvalidOperationException($"Array type '{collectionType.Name}' has no element type.");
        }

        if (collectionType.IsGenericType
            && collectionType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
        {
            return collectionType.GetGenericArguments()[0];
        }

        var enumerableInterface = collectionType
            .GetInterfaces()
            .FirstOrDefault(candidate => candidate.IsGenericType
                && candidate.GetGenericTypeDefinition() == typeof(IEnumerable<>));
        if (enumerableInterface != null)
        {
            return enumerableInterface.GetGenericArguments()[0];
        }

        throw new InvalidOperationException($"Collection type '{collectionType.Name}' has no element type.");
    }

    private static Expression MakeLambda(Expression parameter, Expression predicate)
    {
        var resultParameterVisitor = new ParameterVisitor();
        resultParameterVisitor.Visit(parameter);
        var resultParameter = resultParameterVisitor.Parameter;
        return Expression.Lambda(predicate, (ParameterExpression)resultParameter);
    }

    private class ParameterVisitor : ExpressionVisitor
    {
        public Expression Parameter { get; private set; }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            Parameter = node;
            return node;
        }
    }

    #endregion Private Methods
}
