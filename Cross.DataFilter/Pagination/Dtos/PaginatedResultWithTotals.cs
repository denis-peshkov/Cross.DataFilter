namespace Cross.DataFilter.Pagination.Dtos;

/// <summary>
/// Paginated page plus host-computed totals for the filtered set.
/// </summary>
public class PaginatedResultWithTotals<TDto, TTotals> : PaginatedResult<TDto>
    where TDto : class
    where TTotals : class
{
    /// <summary>
    /// Host-computed totals for the filtered set. Null when the host did not calculate totals.
    /// </summary>
    public TTotals? Totals { get; }

    public PaginatedResultWithTotals(
        int? page,
        int? pageSize,
        long count,
        IReadOnlyCollection<TDto> data,
        TTotals? totals)
        : base(page, pageSize, count, data)
    {
        Totals = totals;
    }
}
