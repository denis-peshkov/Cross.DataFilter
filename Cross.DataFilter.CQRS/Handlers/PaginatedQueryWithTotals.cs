namespace Cross.DataFilter.CQRS.Handlers;

/// <summary>
/// Paginated query whose result is a page plus host-computed totals.
/// </summary>
public abstract record PaginatedQueryWithTotals<TResult, TTotals>
    : Query<PaginatedResultWithTotals<TResult, TTotals>>, IHasPaging
    where TResult : class
    where TTotals : class
{
    public int? Page { get; }

    public int? PageSize { get; }

    public IReadOnlyCollection<SortingDto>? Sorting { get; }

    protected PaginatedQueryWithTotals(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting)
    {
        Page = page;
        PageSize = pageSize;
        Sorting = sorting;
    }
}

public abstract record PaginatedQueryWithTotals<TFilter, TResult, TTotals>
    : PaginatedQueryWithTotals<TResult, TTotals>
    where TFilter : class
    where TResult : class
    where TTotals : class
{
    public TFilter? Filter { get; }

    protected PaginatedQueryWithTotals(
        int? page,
        int? pageSize,
        IReadOnlyCollection<SortingDto>? sorting,
        TFilter? filter)
        : base(page, pageSize, sorting)
    {
        Filter = filter;
    }
}
