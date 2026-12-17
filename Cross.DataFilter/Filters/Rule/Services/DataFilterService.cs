namespace Cross.DataFilter.Filters.Rule.Services;

public class DataFilterService : IDataFilterService
{
    /// <inheritdoc />
    public (int Count, IQueryable<TEntity> Data) GetFiltered<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter, IReadOnlyCollection<SortingDto>? sorting, int? page, int? pageSize, bool includeFilter = false)
        where TEntity : class
    {
        var (entitiesQueryable, count) = GetFilteredPaginated(entities, filter, sorting, page, pageSize, includeFilter);

        return (Count: count, Data: entitiesQueryable);
    }

    /// <inheritdoc />
    public IQueryable<TEntity> GetFiltered<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter, IReadOnlyCollection<SortingDto>? sorting, bool includeFilter = false, IReadOnlyCollection<RemapFieldDto>? remapFields = null)
        where TEntity : class
    {
        entities = includeFilter ? GetIncludeFilter(entities, filter, remapFields) : GetFilter(entities, filter);

        return entities.ApplyOrdering(sorting);
    }

    /// <inheritdoc />
    public (IQueryable<TEntity> Data, int Count) GetFilteredPaginated<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter, IReadOnlyCollection<SortingDto>? sorting, int? page, int? pageSize, bool includeFilter = false, IReadOnlyCollection<RemapFieldDto>? remapFields = null)
        where TEntity : class
    {
        entities = includeFilter ? GetIncludeFilter(entities, filter, remapFields) : GetFilter(entities, filter);

        var ordered = entities.ApplyOrdering(sorting);
        var count = ordered.Count();
        var paged = ordered.ApplyPaging(page, pageSize);

        return (paged, count);
    }

    /// <inheritdoc />
    public IQueryable<TEntity> GetIncludeFilter<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter, IReadOnlyCollection<RemapFieldDto>? remapFields = null)
    {
        var filterPropertiesInfos = filter.GetType().GetProperties();
        foreach (var filterPropertyInfo in filterPropertiesInfos)
        {
            var filterPropertyInfoValue = filterPropertyInfo.GetValue(filter, null)?.ToString();
            if (filterPropertyInfoValue != null)
            {
                var filterPropertyInfoValueSeparator = filterPropertyInfoValue.IndexOf(WellKnownFilterSettings.FILTER_SEPARATOR, StringComparison.OrdinalIgnoreCase);
                if (filterPropertyInfoValueSeparator != -1)
                {
                    var filterPropertyInfoName = filterPropertyInfo.GetCustomAttributes(false).OfType<IncludedMappingAttribute>().SingleOrDefault()?.IncludedEntityProperty
                        ?? filterPropertyInfo.Name;

                    var filterPropertyInfoTargetValue = filterPropertyInfoValue.Substring(0, filterPropertyInfoValueSeparator);

                    var filterPropertyInfoNameSplitted = filterPropertyInfoName.Split(WellKnownFilterSettings.REMAP_FIELD_SEPARATOR);
                    if (filterPropertyInfoNameSplitted.Length > 1 && remapFields != null)
                    {
                        var collectionRemap = remapFields.Where(x => x.CollectionName == filterPropertyInfoName);
                        var filterDestinationPropertyInfoName = filterPropertyInfoNameSplitted[1];

                        entities = FilterRuleHelper.RuleRemapProcessing(entities, collectionRemap, filterDestinationPropertyInfoName, filterPropertyInfoTargetValue, filterPropertyInfoValue);
                    }
                    else
                    {
                        filterPropertyInfoNameSplitted = filterPropertyInfoName.Split(WellKnownFilterSettings.INCLUDED_ENTITY_SEPARATOR);
                        entities = filterPropertyInfoNameSplitted.Length > 1
                            ? FilterRuleHelper.RuleIncludeProcessing(entities, filterPropertyInfoNameSplitted, filterPropertyInfoTargetValue, filterPropertyInfoValue)
                            : FilterRuleHelper.RuleProcessing(entities, filterPropertyInfoName, filterPropertyInfoTargetValue, filterPropertyInfoValue);
                    }
                }
            }
        }

        return entities;
    }

    private static IQueryable<TEntity> GetFilter<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter)
    {
        var filterPropertiesInfos = filter.GetType().GetProperties();
        foreach (var filterPropertyInfo in filterPropertiesInfos)
        {
            var filterPropertyInfoValue = filterPropertyInfo.GetValue(filter, null)?.ToString();
            if (filterPropertyInfoValue != null)
            {
                var filterPropertyInfoValueSeparator = filterPropertyInfoValue.IndexOf(WellKnownFilterSettings.FILTER_SEPARATOR, StringComparison.Ordinal);
                if (filterPropertyInfoValueSeparator != -1)
                {
                    var filterPropertyInfoTargetValue = filterPropertyInfoValue.Substring(0, filterPropertyInfoValueSeparator);

                    entities = FilterRuleHelper.RuleProcessing(entities, filterPropertyInfo.Name, filterPropertyInfoTargetValue, filterPropertyInfoValue);
                }
            }
        }

        return entities;
    }

    /// <inheritdoc />
    public (IQueryable<TEntity> Data, int Count) GetPaginated<TEntity>(IQueryable<TEntity> entities, int? page, int? pageSize)
        where TEntity : class
    {
        var ordered = entities.ApplyOrdering(sorting: null);
        var count = ordered.Count();
        return (ordered.ApplyPaging(page, pageSize), count);
    }
}
