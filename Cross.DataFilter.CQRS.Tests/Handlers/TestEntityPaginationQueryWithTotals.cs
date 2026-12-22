namespace Cross.DataFilter.CQRS.Tests.Handlers;

public sealed record TestEntityPaginationQueryWithTotals
    : PaginatedQueryWithTotals<TestEntityFilter, TestEntity, TestEntityTotals>
{
    public TestEntityPaginationQueryWithTotals(
        int? page,
        int? pageSize,
        IReadOnlyCollection<SortingDto>? sorting,
        TestEntityFilter? filter)
        : base(page, pageSize, sorting, filter)
    {
    }
}

public sealed record TestEntityPaginationQueryWithTotalsNoFilter
    : PaginatedQueryWithTotals<TestEntity, TestEntityTotals>
{
    public TestEntityPaginationQueryWithTotalsNoFilter(
        int? page,
        int? pageSize,
        IReadOnlyCollection<SortingDto>? sorting)
        : base(page, pageSize, sorting)
    {
    }
}

public class TestEntityTotals
{
    public int Count { get; set; }
}
