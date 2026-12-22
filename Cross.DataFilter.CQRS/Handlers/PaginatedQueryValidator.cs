namespace Cross.DataFilter.CQRS.Handlers;

/// <summary>
/// Validates <c>page</c> and <c>pageSize</c> together, each in <c>1..int.MaxValue</c> when set.
/// </summary>
/// <typeparam name="TQuery">Host query that implements <see cref="IHasPaging"/>.</typeparam>
public class PaginatedQueryValidator<TQuery> : AbstractValidator<TQuery>
    where TQuery : IHasPaging
{
    public PaginatedQueryValidator()
    {
        // Apply When only to the current rule so a later When cannot skip the pair NotNull check.
        RuleFor(x => x.Page)
            .NotNull().When(x => x.PageSize.HasValue, ApplyConditionTo.CurrentValidator)
            .InclusiveBetween(1, int.MaxValue).When(x => x.Page.HasValue, ApplyConditionTo.CurrentValidator);

        RuleFor(x => x.PageSize)
            .NotNull().When(x => x.Page.HasValue, ApplyConditionTo.CurrentValidator)
            .InclusiveBetween(1, int.MaxValue).When(x => x.PageSize.HasValue, ApplyConditionTo.CurrentValidator);
    }
}

/// <summary>
/// Validates paging on any <see cref="IHasPaging"/> query.
/// Host query validators inherit <see cref="PaginatedQueryValidator{TQuery}"/>.
/// </summary>
public class PaginatedQueryValidator : PaginatedQueryValidator<IHasPaging>
{
}
