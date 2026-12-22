namespace Cross.DataFilter.CQRS.Tests.Handlers;

public class TestEntityAutoCompleteQueryHandler : AutoCompleteQueryHandler<TestEntityAutoCompleteQuery>
{
    private readonly TestDbContext _dbContext;

    public TestEntityAutoCompleteQueryHandler(
        ILogger<TestEntityAutoCompleteQueryHandler> logger,
        TestDbContext dbContext)
        : base(logger)
    {
        _dbContext = dbContext;
    }

    public override IQueryable<NamedDto> GetQuery(TestEntityAutoCompleteQuery query)
        => _dbContext.TestEntities
            .AsNoTracking()
            .Select(x => new NamedDto { Id = x.Id, Name = x.Name });
}
