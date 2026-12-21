namespace Cross.DataFilter.CQRS.Tests.Handlers;

public class TestEntityAutoCompleteQueryHandler : AutoCompleteQueryHandler<TestEntityAutoCompleteQuery, TestEntityFilter>
{
    private readonly TestDbContext _dbContext;

    public TestEntityAutoCompleteQueryHandler(
        ILogger<TestEntityAutoCompleteQueryHandler> logger,
        TestDbContext dbContext)
        : base(logger)
    {
        _dbContext = dbContext;
    }

    public override IQueryable<NamedDto> GetQuery(TestEntityFilter filter)
        => _dbContext.TestEntities
            .AsNoTracking()
            .Select(x => new NamedDto { Id = x.Id, Name = x.Name });
}
