# Pagination

`Pagination` holds paging contracts, page/sort execution, and autocomplete queries.

## Paging contract — `IHasPaging`

| Member | Type | Role |
|---|---|---|
| `Page` | `int?` | 1-based page. |
| `PageSize` | `int?` | Page length. |

`PaginatedItemsQuery*` and `AutoCompleteQuery*` implement `IHasPaging`.

## Apply paging — `ApplyPaging` / `PaginateAsync`

`page` starts at **1**. `ApplyPaging` skips and takes only when **both** `page` and `pageSize` are set. Otherwise the source is unchanged. The skip offset is `(page - 1) * pageSize` computed in `long`. If that offset is greater than `int.MaxValue`, the page is empty (`Skip` accepts `int` only).

```csharp
var page = source
    .ApplyOrdering(sorting)
    .ApplyPaging(page: 2, pageSize: 20);
```

`PaginateAsync` orders, pages, materializes the page, and counts the source. Apply a Rule or Explicit filter first, then paginate:

```csharp
return await source.PaginateAsync(
    query.Page,
    query.PageSize,
    query.Sorting,
    cancellationToken);
```

Overload with `Select` projects first, then paginates the projection.

## Grid query — `PaginatedItemsQuery<TFilter, TResult>`

| Field | Type | Role |
|---|---|---|
| `page` | `int?` | 1-based page. Send **together** with `pageSize`. |
| `pageSize` | `int?` | Page length. |
| `sorting` | `SortingDto[]?` | Multi-sort. |
| `filter` | `TFilter?` | Host filter DTO. |

```csharp
public sealed record GetProductsQuery : PaginatedItemsQuery<ProductFilter, Product>
{
    public GetProductsQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, ProductFilter? filter)
        : base(page, pageSize, sorting, filter) { }
}
```

`PaginatedItemsQueryValidator` requires `page` and `pageSize` together, each in `1..int.MaxValue` when set.

Result — `PaginatedResult<T>`:

| Field | Meaning |
|---|---|
| `data` | Current page |
| `count` | Rows after filter (before Skip/Take) |
| `page` / `pageSize` | Echo of the request |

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

### Grouped autocomplete DTOs

The default handler returns `NamedDto`. Hosts that return grouped autocomplete rows use `GroupedItemDto<TKey, TValue>` and `GroupedAutoCompleteResult<TKey, TValue>`.

`GroupedItemDto<TKey, TValue>`:

| Field | Meaning |
|---|---|
| `groupName` | Group label |
| `status` | Row flag for the UI |
| `key` | Stored key (`TKey`) |
| `value` | Display value (`TValue`) |

`GroupedAutoCompleteResult<TKey, TValue>` is `AutoCompleteResult<GroupedItemDto<TKey, TValue>>` (`data` + `hasMore`).
