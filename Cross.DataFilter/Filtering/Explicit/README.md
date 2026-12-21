# Explicit filter

Filter is carried on the CQRS query (`PaginatedQuery<TFilter, TResult>.Filter`, `AutoCompleteQuery<TFilter>.Filter` in Cross.DataFilter.CQRS) and applied by the host handler with explicit LINQ `Where` (or equivalent).

The library does not interpret the filter DTO. Use shared sorting/pagination:

```csharp
var q = db.Entities.AsNoTracking();
if (query.Filter?.Name != null)
{
    q = q.Where(x => x.Name == query.Filter.Name);
}

return await q.PaginateAsync(query.Page, query.PageSize, query.Sorting, cancellationToken);
```
