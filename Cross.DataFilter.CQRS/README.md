# Cross.DataFilter.CQRS

Cross.CQRS query bases, paging validators, autocomplete handler, and grouped autocomplete handler. Paging contracts (`IHasPaging`, `PaginatedResult`, `PaginatedResultWithTotals`, `AutoCompleteResult`) and `PaginateAsync` stay in [`Cross.DataFilter`](../README.md).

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

Bind `[FromQuery] SortingDto[] sorting` (or `IReadOnlyCollection<SortingDto>`) and pass that collection to `base`. A missing or empty collection means no client sort.

`PaginatedQueryValidator<TQuery>` requires `page` and `pageSize` together, each in `1..int.MaxValue` when set. Host validators inherit the generic type so DI can resolve `IValidator<TQuery>`. `PaginatedQueryValidator` remains available for `IHasPaging`.

```csharp
public sealed class GetProductsQueryValidator : PaginatedQueryValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
    {
        RuleFor(x => x.Filter).NotNull();
    }
}
```

In the handler, apply the host filter, then call `PaginateAsync`. Details: [`Pagination/README.md`](../Cross.DataFilter/Pagination/README.md).

## Grid query with totals — `PaginatedQueryWithTotals`

`PaginatedQueryWithTotals<TFilter, TResult, TTotals>` is the same paging/sorting/filter envelope, but the query result is `PaginatedResultWithTotals<TResult, TTotals>`. The handler pages as usual and fills `Totals`.

```csharp
public sealed record GetProductReportQuery
    : PaginatedQueryWithTotals<ProductFilter, Product, ProductTotals>
{
    public GetProductReportQuery(
        int? page,
        int? pageSize,
        IReadOnlyCollection<SortingDto>? sorting,
        ProductFilter? filter)
        : base(page, pageSize, sorting, filter) { }
}
```

## Autocomplete

`AutoCompleteQuery<TFilter>` implements `IHasPaging` and carries `filter` plus optional paging. When `pageSize` is set, `AutoCompleteQueryValidator<TQuery>` requires `page > 0` and `pageSize` in `1..500`. Host validators inherit the generic type. `AutoCompleteQueryValidator` remains available for `IHasPaging`.

```csharp
public sealed record GetProductsAutoCompleteQuery : AutoCompleteQuery<ProductFilter>
{
    public GetProductsAutoCompleteQuery(int? page, int? pageSize, ProductFilter filter)
        : base(page, pageSize, filter) { }
}
```

Host handler derives from `AutoCompleteQueryHandler<TQuery>` and implements `GetQuery(query)`. The handler:

1. Builds `IQueryable<NamedDto>` from the host query.
2. Orders by `Name` when `OrderByName` is true (default).
3. If both `page` and `pageSize` are set, skips `(page - 1) * pageSize` (same `long` offset rule as `ApplyPaging`) and takes `pageSize + 1` rows.
4. Sets `HasMore` when the extra row exists, then trims to `pageSize`.

```csharp
public sealed class GetProductsAutoCompleteQueryHandler
    : AutoCompleteQueryHandler<GetProductsAutoCompleteQuery>
{
    private readonly AppDbContext _db;

    public GetProductsAutoCompleteQueryHandler(
        ILogger<GetProductsAutoCompleteQueryHandler> logger,
        AppDbContext db)
        : base(logger)
    {
        _db = db;
    }

    public override IQueryable<NamedDto> GetQuery(GetProductsAutoCompleteQuery query)
        => _db.Products
            .AsNoTracking()
            .Where(x => query.Filter.Name == null || x.Name.Contains(query.Filter.Name))
            .Select(x => new NamedDto { Id = x.Id, Name = x.Name });
}
```

Result — `AutoCompleteResult`: `data` (`NamedDto`: `id`, `name`) and `hasMore`.

Rule filtering is optional. If the same grid DTO is reused, run the rule engine inside `GetQuery`.

## Grouped autocomplete — `GroupedAutoCompleteQuery`

`GroupedAutoCompleteQuery<TFilter, TKey, TValue>` is the paging envelope for hosts that return `GroupedAutoCompleteResult<TKey, TValue>`. It implements `IHasPaging` and carries `filter`. Paging uses the same `AutoCompleteQueryValidator<TQuery>` rules as `AutoCompleteQuery`.

When grouped rows come from `IQueryable<GroupedItemDto<TKey, TValue>>`, the host handler derives from `GroupedAutoCompleteQueryHandler<TQuery, TKey, TValue>` and implements `GetQuery(query)`. The handler pages like `AutoCompleteQueryHandler`: if both `page` and `pageSize` are set, it takes `pageSize + 1` rows and sets `HasMore`. The host query must already return rows in display order. Remote calls and host-only grouping stay in a custom `QueryHandler`.

```csharp
public sealed record GetTemplatesGroupedAutoCompleteQuery
    : GroupedAutoCompleteQuery<TemplateFilter, Guid, TemplateDto>
{
    public GetTemplatesGroupedAutoCompleteQuery(int? page, int? pageSize, TemplateFilter filter)
        : base(page, pageSize, filter) { }
}
```

`GroupedItemDto<TKey, TValue>` and `GroupedAutoCompleteResult<TKey, TValue>` stay in [`Pagination/README.md`](../Cross.DataFilter/Pagination/README.md).
