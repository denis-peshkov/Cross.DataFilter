using Cross.DataFilter.Pagination.Handlers;
using Cross.DataFilter.Sorting.Dtos;

namespace Cross.DataFilter.Tests;

public sealed record TestEntityPaginationQuery : PaginatedQuery<TestEntityFilter, TestEntity>
{
    public TestEntityPaginationQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, TestEntityFilter? filter)
        : base(page, pageSize, sorting, filter)
    {
    }
}
