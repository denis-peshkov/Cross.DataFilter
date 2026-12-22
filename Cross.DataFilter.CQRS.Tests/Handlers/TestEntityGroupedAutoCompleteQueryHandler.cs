namespace Cross.DataFilter.CQRS.Tests.Handlers;

public class TestEntityGroupedAutoCompleteQueryHandler
    : GroupedAutoCompleteQueryHandler<TestGroupedAutoCompleteQuery, int, string>
{
    private readonly TestDbContext _dbContext;

    public TestEntityGroupedAutoCompleteQueryHandler(
        ILogger<TestEntityGroupedAutoCompleteQueryHandler> logger,
        TestDbContext dbContext)
        : base(logger)
    {
        _dbContext = dbContext;
    }

    public override IQueryable<GroupedItemDto<int, string>> GetQuery(TestGroupedAutoCompleteQuery query)
    {
        var testEntities = _dbContext.TestEntities
            .AsNoTracking()
            .OrderBy(x => x.Id);

        if (query.Filter?.Name != null)
        {
            testEntities = Queryable.Where(testEntities, x => x.Name == query.Filter.Name)
                .OrderBy(x => x.Id);
        }

        return testEntities.Select(x => new GroupedItemDto<int, string>
        {
            GroupName = "Entities",
            Status = true,
            Key = x.Id,
            Value = x.Name
        });
    }
}
