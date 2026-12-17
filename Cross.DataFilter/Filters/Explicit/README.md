# Explicit filter

Filter is carried on the CQRS query (`PaginatedItemsQuery<TFilter, TResult>.Filter`, `AutoCompleteQuery<TFilter>.Filter`) and applied by the host handler with explicit LINQ `Where` (or equivalent).

The library does not interpret the filter DTO. Use shared sorting/pagination:

```csharp
var q = db.Entities.AsNoTracking();
if (query.Filter?.Name != null)
{
    q = q.Where(x => x.Name == query.Filter.Name);
}

return await q.PaginateAsync(query.Page, query.PageSize, query.Sorting, cancellationToken);
```

For string-rule / reflection filtering, see `Filters/Rule`.
