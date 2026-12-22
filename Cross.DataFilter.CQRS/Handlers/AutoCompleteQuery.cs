namespace Cross.DataFilter.CQRS.Handlers;

public abstract record AutoCompleteQuery : Query<AutoCompleteResult>, IHasPaging
{
    public int? Page { get; }

    public int? PageSize { get; }

    public IReadOnlyCollection<SortingDto>? Sorting { get; }

    protected AutoCompleteQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting)
    {
        Page = page;
        PageSize = pageSize;
        Sorting = sorting;
    }
}

public abstract record AutoCompleteQuery<TFilter> : AutoCompleteQuery
{
    public TFilter Filter { get; }

    protected AutoCompleteQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, TFilter filter)
        : base(page, pageSize, sorting)
    {
        Filter = filter;
    }
}
