namespace Cross.DataFilter.CQRS.Handlers;

public abstract class AutoCompleteQueryHandler<TQuery> : QueryHandler<TQuery, AutoCompleteResult>
    where TQuery : AutoCompleteQuery
{
    public AutoCompleteQueryHandler(ILogger<AutoCompleteQueryHandler<TQuery>> logger)
        : base(logger)
    {
    }

    public abstract IQueryable<NamedDto> GetQuery(TQuery query);

    protected override async Task<AutoCompleteResult> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        IQueryable<NamedDto> dbQuery = GetQuery(query)
            .ApplySorting(query.Sorting);

        if (query is { PageSize: not null, Page: not null })
        {
            if (!PagingHelper.TryGetSkipCount(query.Page.Value, query.PageSize.Value, out var skipCount))
            {
                dbQuery = dbQuery.Take(0);
            }
            else
            {
                dbQuery = dbQuery.Skip(skipCount).Take(query.PageSize.Value + 1);
            }
        }

        var result = new AutoCompleteResult
        {
            Data = await dbQuery.ToListAsync(cancellationToken).ConfigureAwait(false),
            HasMore = false
        };

        // Fetch pageSize + 1 rows; an extra row means HasMore, then trim the list to pageSize.
        if (result.Data.Count > query.PageSize)
        {
            result.HasMore = true;
            result.Data = result.Data.Take(query.PageSize.Value).ToList();
        }

        return result;
    }
}
