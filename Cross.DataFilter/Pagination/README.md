# Pagination

`Pagination` holds paging contracts and page/sort execution. Cross.CQRS query bases and the autocomplete handler live in [`Cross.DataFilter.CQRS`](../../Cross.DataFilter.CQRS/README.md).

## Paging contract — `IHasPaging`

| Member | Type | Role |
|---|---|---|
| `Page` | `int?` | 1-based page. |
| `PageSize` | `int?` | Page length. |

`PaginatedQuery*` and `AutoCompleteQuery*` in Cross.DataFilter.CQRS implement `IHasPaging`.

## Apply paging — `ApplyPaging` / `PaginateAsync`

`page` starts at **1**. `ApplyPaging` skips and takes only when **both** `page` and `pageSize` are set. Otherwise the source is unchanged. The skip offset is `(page - 1) * pageSize` computed in `long`. If that offset is greater than `int.MaxValue`, the page is empty (`Skip` accepts `int` only).

```csharp
var page = source
    .ApplySorting(sorting)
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

Result — `PaginatedResult<T>`:

| Field | Meaning |
|---|---|
| `data` | Current page |
| `count` | Rows after filter (before Skip/Take) |
| `page` / `pageSize` | Echo of the request |

`PaginatedResultWithTotals<TDto, TTotals>` adds `totals` for the filtered set. The host computes totals; the library only carries the value.

HTTP hosts bind `SortingDto[]` (or `IReadOnlyCollection<SortingDto>`). A missing collection, or an empty one, means no client sort.

## Autocomplete results

`AutoCompleteResult` is `data` (`NamedDto`: `id`, `name`) and `hasMore`.

### Grouped autocomplete DTOs

Hosts that return grouped autocomplete rows use `GroupedItemDto<TKey, TValue>` and `GroupedAutoCompleteResult<TKey, TValue>`.

`GroupedItemDto<TKey, TValue>`:

| Field | Meaning |
|---|---|
| `groupName` | Group label |
| `status` | Row flag for the UI |
| `key` | Stored key (`TKey`) |
| `value` | Display value (`TValue`) |

`GroupedAutoCompleteResult<TKey, TValue>` is `AutoCompleteResult<GroupedItemDto<TKey, TValue>>` (`data` + `hasMore`).

Cross.CQRS hosts can inherit `GroupedAutoCompleteQuery<TFilter, TKey, TValue>` from [`Cross.DataFilter.CQRS`](../../Cross.DataFilter.CQRS/README.md). The grouped handler stays in the host.
