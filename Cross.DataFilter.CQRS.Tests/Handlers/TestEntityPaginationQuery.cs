namespace Cross.DataFilter.CQRS.Tests.Handlers;

public sealed record TestEntityPaginationQuery : PaginatedQuery<TestEntityFilter, TestEntity>
{
    public TestEntityPaginationQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, TestEntityFilter? filter)
        : base(page, pageSize, sorting, filter)
    {
    }
}
