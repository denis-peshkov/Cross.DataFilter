namespace Cross.DataFilter.Sorting.Extensions;

public static class SortingExtensions
{
    public static IOrderedQueryable<TEntity> ApplySorting<TEntity>(this IEnumerable<TEntity> source)
        => source.ApplySorting(Array.Empty<SortingDto>());

    public static IOrderedQueryable<TEntity> ApplySorting<TEntity>(this IEnumerable<TEntity> source, IReadOnlyCollection<SortingDto>? sorting)
        => source.AsQueryable().ApplySorting(sorting);

    public static IOrderedQueryable<TEntity> ApplySorting<TEntity>(this IQueryable<TEntity> source)
        => source.ApplySorting(Array.Empty<SortingDto>());

    public static IOrderedQueryable<TEntity> ApplySorting<TEntity>(this IQueryable<TEntity> source, IReadOnlyCollection<SortingDto>? sorting)
    {
        ArgumentNullException.ThrowIfNull(source);

        sorting ??= Array.Empty<SortingDto>();

        var type = typeof(TEntity);
        var props = type.GetRuntimeProperties().ToList();
        var appliedSortNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (sorting.Any())
        {
            foreach (var sort in sorting)
            {
                var resolvedProperty = GetProperty(props, sort.SortPropertyName);
                var sortProperty = resolvedProperty.Property;
                if (sortProperty.GetCustomAttribute<NoSortAttribute>() != null)
                {
                    throw new ArgumentException($"Sort on property {sort.SortPropertyName} not allowed in {type.Name}");
                }

                source = source.AddOrder(sortProperty, sort.SortDirection ?? SortDirectionEnum.Asc, resolvedProperty.Path);
                appliedSortNames.Add(resolvedProperty.Path.Split('.')[0]);
            }
        }
        else
        {
            var data = props
                .Select(x => new
                {
                    Property = x,
                    Attr = x.GetCustomAttribute<DefaultSortAttribute>()
                })
                .Where(x => x.Attr != null)
                .OrderBy(x => x.Attr!.Order)
                .ToList();
            foreach (var p in data)
            {
                source = source.AddOrder(p.Property, p.Attr!.Direction);
                appliedSortNames.Add(p.Property.Name);
            }
        }

        // Required keys always follow the primary sort so equal client keys stay stable.
        var requiredSorts = props
            .Select(x => new
            {
                Property = x,
                Attr = x.GetCustomAttribute<RequiredSortAttribute>()
            })
            .Where(x => x.Attr != null)
            .OrderBy(x => x.Attr!.Order);

        foreach (var sort in requiredSorts)
        {
            if (appliedSortNames.Contains(sort.Property.Name))
            {
                continue;
            }

            source = source.AddOrder(sort.Property, sort.Attr!.Direction);
            appliedSortNames.Add(sort.Property.Name);
        }

        if (appliedSortNames.Count == 0)
        {
            // Stable Skip/Take: default Id Asc when no client sort, [DefaultSort], or [RequiredSort].
            var idProperty = props.FirstOrDefault(x => string.Equals(x.Name, "Id", StringComparison.OrdinalIgnoreCase));
            if (idProperty != null)
            {
                source = source.AddOrder(idProperty, SortDirectionEnum.Asc);
            }
        }

        return (IOrderedQueryable<TEntity>)source;
    }

    private static (PropertyInfo Property, string Path) GetProperty(IEnumerable<PropertyInfo> props, string sortPropertyName)
    {
        var names = sortPropertyName.Split('.', StringSplitOptions.RemoveEmptyEntries);

        PropertyInfo currentProp = null;
        var currentProps = props;
        var pathParts = new List<string>();

        foreach (var name in names)
        {
            currentProp = currentProps
                    .Where(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)
                        || string.Equals(x.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name, name, StringComparison.OrdinalIgnoreCase))
                    .FirstOrDefault()
                ?? throw new NotSupportedException();

            pathParts.Add(currentProp.Name);
            currentProps = currentProp.PropertyType.GetProperties();
        }

        if (currentProp == null)
        {
            throw new NotSupportedException();
        }

        return (currentProp, string.Join(".", pathParts));
    }

    private static IOrderedQueryable<T> AddOrder<T>(this IQueryable<T> query, PropertyInfo sortProperty, SortDirectionEnum sortDirectionEnum = SortDirectionEnum.Asc, string? sortPath = null)
    {
        var names = sortProperty.GetCustomAttribute<SortByAttribute>()?.PropertyNames.ToList();
        if (names != null)
        {
            foreach (var singlName in names)
            {
                query = query.AddSingleOrder(singlName, sortDirectionEnum);
            }

            return (IOrderedQueryable<T>)query;
        }

        // Nested client names must keep the full CLR path; the leaf property name alone sorts the wrong member.
        var name = sortPath ?? sortProperty.Name;

        if (sortProperty.PropertyType.IsClass && sortProperty.PropertyType != typeof(string))
        {
            var props = sortProperty.PropertyType
                .GetRuntimeProperties()
                .Where(x => x.GetCustomAttributes<DefaultSortAttribute>().Any());

            names = props.Select(x => $"{name}.{x.Name}").ToList();

            foreach (var propName in names)
            {
                query = query.AddSingleOrder(propName, sortDirectionEnum);
            }

            return (IOrderedQueryable<T>)query;
        }

        return query.AddSingleOrder(name, sortDirectionEnum);
    }

    private static IOrderedQueryable<T> AddSingleOrder<T>(this IQueryable<T> query, string name, SortDirectionEnum sortDirectionEnum = SortDirectionEnum.Asc)
        => query.Expression.Type == typeof(IOrderedQueryable<T>)
            ? query.ThenBy(name, sortDirectionEnum == SortDirectionEnum.Desc)
            : query.OrderBy(name, sortDirectionEnum == SortDirectionEnum.Desc);

    private static IOrderedQueryable<TSource> OrderBy<TSource>(this IQueryable<TSource> source, string propName, bool desc = false)
        => SortBy(source, propName, desc ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy));

    private static IOrderedQueryable<TSource> ThenBy<TSource>(this IQueryable<TSource> source, string propName, bool desc = false)
        => SortBy(source, propName, desc ? nameof(Queryable.ThenByDescending) : nameof(Queryable.ThenBy));

    private static IOrderedQueryable<TSource> SortBy<TSource>(IQueryable<TSource> source, string propName, string operationName)
    {
        var type = typeof(TSource);
        var props = propName.Split('.', StringSplitOptions.RemoveEmptyEntries);

        var par = Expression.Parameter(type);
        PropertyInfo? prop = null;
        Expression exp = par;
        foreach (var name in props)
        {
            var parent = exp;
            prop = parent.Type.GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (prop == null)
            {
                throw new NotSupportedException($"Sorting not possible by {propName}: property '{name}' was not found on '{parent.Type.Name}'.");
            }

            var member = Expression.Property(parent, prop);
            // Skip the root entity; a missing navigation must not dereference the next segment.
            exp = parent != par && CanBeNull(parent.Type)
                ? MakeNullSafeMemberAccess(parent, member)
                : member;
        }

        if (prop != null)
        {
            if (prop.PropertyType == typeof(string))
            {
                var toLower = prop.PropertyType.GetMethod(nameof(string.ToLower), Array.Empty<Type>());
                if (toLower != null)
                {
                    // Keep null keys null so ToLower is not invoked on a missing string.
                    exp = Expression.Condition(
                        Expression.Equal(exp, Expression.Constant(null, typeof(string))),
                        Expression.Constant(null, typeof(string)),
                        Expression.Call(exp, toLower));
                }
            }

            var l = Expression.Lambda(Expression.GetFuncType(type, exp.Type), exp, par);
            var meth = typeof(Queryable).GetMethods()
                .Where(m => m.Name == operationName)
                .First();
            if (meth.MakeGenericMethod(type, exp.Type)
                    .Invoke(null, new object[] { source, l }) is IOrderedQueryable<TSource> res)
            {
                return res;
            }
        }

        throw new NotSupportedException($"Sorting not possible by {propName}");
    }

    private static bool CanBeNull(Type type)
        => !type.IsValueType || Nullable.GetUnderlyingType(type) != null;

    private static Expression MakeNullSafeMemberAccess(Expression parent, Expression member)
    {
        var memberType = member.Type;
        var memberValue = member;
        // Value-type leaves cannot carry a missing navigation unless lifted to Nullable<T>.
        if (memberType.IsValueType && Nullable.GetUnderlyingType(memberType) == null)
        {
            memberType = typeof(Nullable<>).MakeGenericType(memberType);
            memberValue = Expression.Convert(member, memberType);
        }

        return Expression.Condition(
            Expression.Equal(parent, Expression.Constant(null, parent.Type)),
            Expression.Constant(null, memberType),
            memberValue);
    }
}
