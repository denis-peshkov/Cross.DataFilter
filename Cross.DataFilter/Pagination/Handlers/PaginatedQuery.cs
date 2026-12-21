namespace Cross.DataFilter.Pagination.Handlers;

public abstract record PaginatedQuery<TResult> : Query<PaginatedResult<TResult>>, IHasPaging
    where TResult : class
{
    public int? Page { get; }

    public int? PageSize { get; }

    public IReadOnlyCollection<SortingDto>? Sorting { get; }

    protected PaginatedQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting)
    {
        Page = page;
        PageSize = pageSize;
        Sorting = sorting;
    }
}

public abstract record PaginatedQuery<TFilter, TResult> : PaginatedQuery<TResult>
    where TFilter : class
    where TResult : class
{
    public TFilter? Filter { get; }

    protected PaginatedQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, TFilter? filter)
        : base(page, pageSize, sorting)
    {
        Filter = filter;
    }
}
