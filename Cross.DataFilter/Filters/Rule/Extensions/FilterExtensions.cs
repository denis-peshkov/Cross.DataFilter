namespace Cross.DataFilter.Filters.Rule.Extensions;

/// <summary>
/// Rule-filter engine. Sorting and paging stay on shared Pagination / Sorting helpers.
/// </summary>
public static class FilterExtensions
{
    /// <summary>
    /// Applies <c>value-|-rule</c> filters from <paramref name="filter"/> and returns the filtered query.
    /// Default mode matches filter property names to root entity properties.
    /// When <paramref name="includeFilter"/> is true, walks nested <c>_</c> paths and optional <c>_To_</c> remap.
    /// </summary>
    /// <typeparam name="TEntity">Entity type.</typeparam>
    /// <typeparam name="TFilter">Host filter DTO. Participating properties must stringify to the protocol.</typeparam>
    /// <param name="entities">Source query.</param>
    /// <param name="filter">Filter DTO. Must not be null.</param>
    /// <param name="includeFilter">When true, walk nested <c>_</c> paths and optional remap.</param>
    /// <param name="remapFields">Label-to-id rows used when <paramref name="includeFilter"/> is true.</param>
    /// <returns>Filtered query without sorting or paging.</returns>
    public static IQueryable<TEntity> ApplyFilter<TEntity, TFilter>(
        this IQueryable<TEntity> entities,
        TFilter filter,
        bool includeFilter = false,
        IReadOnlyCollection<RemapFieldDto>? remapFields = null)
        where TEntity : class
    {
        return includeFilter
            ? entities.ApplyIncludeFilter(filter, remapFields)
            : entities.ApplyFlatFilter(filter);
    }

    /// <summary>
    /// Applies nested and remap rules. Paths use <c>_</c>; remap paths contain <c>_To_</c>.
    /// </summary>
    /// <typeparam name="TEntity">Entity type.</typeparam>
    /// <typeparam name="TFilter">Host filter DTO.</typeparam>
    /// <param name="entities">Source query.</param>
    /// <param name="filter">Filter DTO. Must not be null.</param>
    /// <param name="remapFields">Label-to-id rows for remap paths.</param>
    /// <returns>Filtered query without sorting or paging.</returns>
    private static IQueryable<TEntity> ApplyIncludeFilter<TEntity, TFilter>(
        this IQueryable<TEntity> entities,
        TFilter filter,
        IReadOnlyCollection<RemapFieldDto>? remapFields = null)
    {
        var filterPropertiesInfos = filter.GetType().GetProperties();
        foreach (var filterPropertyInfo in filterPropertiesInfos)
        {
            var filterPropertyInfoValue = filterPropertyInfo.GetValue(filter, null)?.ToString();
            if (filterPropertyInfoValue != null)
            {
                var filterPropertyInfoValueSeparator = filterPropertyInfoValue.IndexOf(FilterProtocol.FILTER_SEPARATOR, StringComparison.OrdinalIgnoreCase);
                if (filterPropertyInfoValueSeparator != -1)
                {
                    var filterPropertyInfoName = filterPropertyInfo.GetCustomAttributes(false).OfType<IncludedMappingAttribute>().SingleOrDefault()?.IncludedEntityProperty
                        ?? filterPropertyInfo.Name;

                    var filterPropertyInfoTargetValue = filterPropertyInfoValue.Substring(0, filterPropertyInfoValueSeparator);

                    var filterPropertyInfoNameSplitted = filterPropertyInfoName.Split(FilterProtocol.REMAP_FIELD_SEPARATOR);
                    if (filterPropertyInfoNameSplitted.Length > 1 && remapFields != null)
                    {
                        var collectionRemap = remapFields.Where(x => x.CollectionName == filterPropertyInfoName);
                        var filterDestinationPropertyInfoName = filterPropertyInfoNameSplitted[1];

                        entities = FilterRuleHelper.RuleRemapProcessing(entities, collectionRemap, filterDestinationPropertyInfoName, filterPropertyInfoTargetValue, filterPropertyInfoValue);
                    }
                    else
                    {
                        filterPropertyInfoNameSplitted = filterPropertyInfoName.Split(FilterProtocol.INCLUDED_ENTITY_SEPARATOR);
                        entities = filterPropertyInfoNameSplitted.Length > 1
                            ? FilterRuleHelper.RuleIncludeProcessing(entities, filterPropertyInfoNameSplitted, filterPropertyInfoTargetValue, filterPropertyInfoValue)
                            : FilterRuleHelper.RuleProcessing(entities, filterPropertyInfoName, filterPropertyInfoTargetValue, filterPropertyInfoValue);
                    }
                }
            }
        }

        return entities;
    }

    /// <summary>
    /// Applies flat rules. Filter property names must match root entity properties.
    /// </summary>
    /// <typeparam name="TEntity">Entity type.</typeparam>
    /// <typeparam name="TFilter">Host filter DTO.</typeparam>
    /// <param name="entities">Source query.</param>
    /// <param name="filter">Filter DTO. Must not be null.</param>
    /// <returns>Filtered query without sorting or paging.</returns>
    private static IQueryable<TEntity> ApplyFlatFilter<TEntity, TFilter>(this IQueryable<TEntity> entities, TFilter filter)
    {
        var filterPropertiesInfos = filter.GetType().GetProperties();
        foreach (var filterPropertyInfo in filterPropertiesInfos)
        {
            var filterPropertyInfoValue = filterPropertyInfo.GetValue(filter, null)?.ToString();
            if (filterPropertyInfoValue != null)
            {
                var filterPropertyInfoValueSeparator = filterPropertyInfoValue.IndexOf(FilterProtocol.FILTER_SEPARATOR, StringComparison.Ordinal);
                if (filterPropertyInfoValueSeparator != -1)
                {
                    var filterPropertyInfoTargetValue = filterPropertyInfoValue.Substring(0, filterPropertyInfoValueSeparator);

                    entities = FilterRuleHelper.RuleProcessing(entities, filterPropertyInfo.Name, filterPropertyInfoTargetValue, filterPropertyInfoValue);
                }
            }
        }

        return entities;
    }
}
