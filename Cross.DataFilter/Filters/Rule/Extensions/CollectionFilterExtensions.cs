namespace Cross.DataFilter.Filters.Rule.Extensions;

public static class CollectionFilterExtensions
{
    private const string PROPERTY_TYPE_NAME = "Nullable`1";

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
}
