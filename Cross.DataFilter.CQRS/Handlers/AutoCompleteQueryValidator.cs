namespace Cross.DataFilter.CQRS.Handlers;

/// <summary>
/// When <c>pageSize</c> is set, requires <c>page &gt; 0</c> and <c>pageSize</c> in <c>1..500</c>.
/// </summary>
/// <typeparam name="TQuery">Host query that implements <see cref="IHasPaging"/>.</typeparam>
public class AutoCompleteQueryValidator<TQuery> : AbstractValidator<TQuery>
    where TQuery : IHasPaging
{
    public AutoCompleteQueryValidator()
    {
        When(x => x.PageSize.HasValue, () =>
        {
            RuleFor(p => p.Page).NotNull().GreaterThan(0);
            RuleFor(p => p.PageSize).InclusiveBetween(1, 500);
        });
    }
}

/// <summary>
/// Validates paging on any <see cref="IHasPaging"/> autocomplete query.
/// Host query validators inherit <see cref="AutoCompleteQueryValidator{TQuery}"/>.
/// </summary>
public class AutoCompleteQueryValidator : AutoCompleteQueryValidator<IHasPaging>
{
}
