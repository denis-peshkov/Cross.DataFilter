namespace Cross.DataFilter.Pagination.Handlers;

public class PaginatedItemsQueryValidator : AbstractValidator<IHasPaging>
{
    public PaginatedItemsQueryValidator()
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
