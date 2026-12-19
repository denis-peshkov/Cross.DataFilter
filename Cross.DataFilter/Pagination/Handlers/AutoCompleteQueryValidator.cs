namespace Cross.DataFilter.Pagination.Handlers;

public class AutoCompleteQueryValidator : AbstractValidator<IHasPaging>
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
