# Cross.DataFilter.CQRS

Cross.CQRS query bases, paging validators, and the autocomplete handler. Paging contracts (`IHasPaging`, `PaginatedResult`, `AutoCompleteResult`) and `PaginateAsync` stay in [`Cross.DataFilter`](../README.md).

Install:

```
Install-Package Cross.DataFilter.CQRS
```

Public namespace: `Cross.DataFilter.CQRS`.

## Grid query — `PaginatedQuery<TFilter, TResult>`

| Field | Type | Role |
|---|---|---|
| `page` | `int?` | 1-based page. Send **together** with `pageSize`. |
| `pageSize` | `int?` | Page length. |
| `sorting` | `SortingDto[]?` | Multi-sort. |
| `filter` | `TFilter?` | Host filter DTO. |

```csharp
public sealed record GetProductsQuery : PaginatedQuery<ProductFilter, Product>
{
    public GetProductsQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, ProductFilter? filter)
        : base(page, pageSize, sorting, filter) { }
}
```

`PaginatedQueryValidator` requires `page` and `pageSize` together, each in `1..int.MaxValue` when set.

In the handler, apply the host filter, then call `PaginateAsync`. Details: [`Pagination/README.md`](../Cross.DataFilter/Pagination/README.md).

## Autocomplete

`AutoCompleteQuery<TFilter>` implements `IHasPaging` and carries `filter` plus optional paging. When `pageSize` is set, `AutoCompleteQueryValidator` requires `page > 0` and `pageSize` in `1..500`.

```csharp
public sealed record GetProductsAutoCompleteQuery : AutoCompleteQuery<ProductFilter>
{
    public GetProductsAutoCompleteQuery(int? page, int? pageSize, ProductFilter filter)
        : base(page, pageSize, filter) { }
}
```

Host handler derives from `AutoCompleteQueryHandler<TQuery, TFilter>` and implements `GetQuery(filter)`. The handler:

1. Builds `IQueryable<NamedDto>` from the host query.
2. Orders by `Name` when `OrderByName` is true (default).
3. If both `page` and `pageSize` are set, skips `(page - 1) * pageSize` (same `long` offset rule as `ApplyPaging`) and takes `pageSize + 1` rows.
4. Sets `HasMore` when the extra row exists, then trims to `pageSize`.

```csharp
public sealed class GetProductsAutoCompleteQueryHandler
    : AutoCompleteQueryHandler<GetProductsAutoCompleteQuery, ProductFilter>
{
    private readonly AppDbContext _db;

    public GetProductsAutoCompleteQueryHandler(
        ILogger<GetProductsAutoCompleteQueryHandler> logger,
        AppDbContext db)
        : base(logger)
    {
        _db = db;
    }

    public override IQueryable<NamedDto> GetQuery(ProductFilter filter)
        => _db.Products
            .AsNoTracking()
            .Where(x => filter.Name == null || x.Name.Contains(filter.Name))
            .Select(x => new NamedDto { Id = x.Id, Name = x.Name });
}
```

Result — `AutoCompleteResult`: `data` (`NamedDto`: `id`, `name`) and `hasMore`.

Rule filtering is optional. If the same grid DTO is reused, run the rule engine inside `GetQuery`.
