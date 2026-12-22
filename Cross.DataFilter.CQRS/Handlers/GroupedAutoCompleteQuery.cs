namespace Cross.DataFilter.CQRS.Handlers;

/// <summary>
/// Grouped autocomplete query whose result is <see cref="GroupedAutoCompleteResult{TKey, TValue}"/>.
/// The host keeps the handler; this type is the paging envelope only.
/// </summary>
public abstract record GroupedAutoCompleteQuery<TKey, TValue>
    : Query<GroupedAutoCompleteResult<TKey, TValue>>, IHasPaging
{
    public int? Page { get; }

    public int? PageSize { get; }

    public IReadOnlyCollection<SortingDto>? Sorting { get; }

    protected GroupedAutoCompleteQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting)
    {
        Page = page;
        PageSize = pageSize;
        Sorting = sorting;
    }
}

/// <summary>
/// Grouped autocomplete query with a host filter DTO.
/// </summary>
public abstract record GroupedAutoCompleteQuery<TFilter, TKey, TValue>
    : GroupedAutoCompleteQuery<TKey, TValue>
{
    public TFilter Filter { get; }

    protected GroupedAutoCompleteQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, TFilter filter)
        : base(page, pageSize, sorting)
    {
        Filter = filter;
    }
}
