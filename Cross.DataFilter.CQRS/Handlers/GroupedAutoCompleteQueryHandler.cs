namespace Cross.DataFilter.CQRS.Handlers;

/// <summary>
/// Host handler for <see cref="GroupedAutoCompleteQuery{TKey, TValue}"/> when rows come from <see cref="IQueryable{T}"/>.
/// </summary>
/// <typeparam name="TQuery">Host query that inherits <see cref="GroupedAutoCompleteQuery{TKey, TValue}"/>.</typeparam>
/// <typeparam name="TKey">Stored key.</typeparam>
/// <typeparam name="TValue">Display value.</typeparam>
public abstract class GroupedAutoCompleteQueryHandler<TQuery, TKey, TValue> : QueryHandler<TQuery, GroupedAutoCompleteResult<TKey, TValue>>
    where TQuery : GroupedAutoCompleteQuery<TKey, TValue>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GroupedAutoCompleteQueryHandler{TQuery, TKey, TValue}"/> class.
    /// </summary>
    /// <param name="logger">Typed logger.</param>
    public GroupedAutoCompleteQueryHandler(ILogger<GroupedAutoCompleteQueryHandler<TQuery, TKey, TValue>> logger)
        : base(logger)
    {
    }

    /// <summary>
    /// Builds the filtered, already ordered grouped rows. Paging and <c>HasMore</c> run in <see cref="HandleAsync"/>.
    /// </summary>
    /// <param name="query">Host query.</param>
    /// <returns>Grouped autocomplete rows.</returns>
    public abstract IQueryable<GroupedItemDto<TKey, TValue>> GetQuery(TQuery query);

    /// <inheritdoc />
    protected override async Task<GroupedAutoCompleteResult<TKey, TValue>> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        IQueryable<GroupedItemDto<TKey, TValue>> dbQuery = GetQuery(query)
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

        var result = new GroupedAutoCompleteResult<TKey, TValue>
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
