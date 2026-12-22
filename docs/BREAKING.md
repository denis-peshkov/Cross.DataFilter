# Breaking changes (NuGet consumers)

Breaking changes for **Cross.DataFilter**, grouped by **from → to** package version.
Sections are **newest first** (top) → **oldest last** (bottom). When skipping releases, apply every intervening section **from oldest to newest** (bottom-up through the relevant range).

| Upgrade path | Section |
|---|---|
| `2.0.4` → `3.0.0+` | [From 2.0.4 to 3.0.0](#from-204-to-300) |
| `1.0.1` → `2.0.0+` | [From 1.0.1 to 2.0.0](#from-101-to-200) |

Breaking-change details live **only** in this file. [`Cross.DataFilter/config.nuspec`](../Cross.DataFilter/config.nuspec) `releaseNotes` should link here and must not duplicate the versioned sections.

---

## From 2.0.4 to 3.0.0

Release: [v3.0.0](https://github.com/denis-peshkov/Cross.DataFilter/releases/tag/v3.0.0) ([PR #4](https://github.com/denis-peshkov/Cross.DataFilter/pull/4)).

### Public namespaces

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| DTOs | `Cross.DataFilter.Dtos` | `Cross.DataFilter.Pagination.Dtos` (`SortingDto` → `Cross.DataFilter.Sorting.Dtos`) |
| Query handlers / query bases / validators | `Cross.DataFilter.Handlers` | `Cross.DataFilter.CQRS` (package `Cross.DataFilter.CQRS`) |
| Pagination extensions | `Cross.DataFilter.Extensions` (`PaginatedExtensions`) | `Cross.DataFilter.Pagination.Extensions` |
| Sort attributes / enums / sorting | `Cross.DataFilter.Attributes` / `.Enums` / `.Extensions` (`OrderingExtension`, `ApplyOrdering`) | `Cross.DataFilter.Sorting.Attributes` / `.Enums` / `.Extensions` (`SortingExtensions`, `ApplySorting`) |
| Host setup | README `services.AddCrossDataFilter()` | query extensions (`ApplyFiltering`, `PaginateAsync`, `ApplySorting`) |

**Action:** update `using` directives (or fully-qualified names) for pagination, sorting, and DTO types. Drop `AddCrossDataFilter()` from host startup if it was copied from the README.

### Grouped autocomplete DTOs

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| Grouped row | `Cross.DataFilter.Dtos.AutoCompleteItemDto<TKey, TValue>` | `Cross.DataFilter.Pagination.Dtos.GroupedItemDto<TKey, TValue>` |
| Grouped result | `Cross.DataFilter.Dtos.AutoCompleteGroupedResult<TKey, TValue>` | `Cross.DataFilter.Pagination.Dtos.GroupedAutoCompleteResult<TKey, TValue>` |

**Action:** rename host references to `GroupedItemDto<TKey, TValue>` and `GroupedAutoCompleteResult<TKey, TValue>`.

### Rule filter API

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| Rule filtering | not in the package | `Cross.DataFilter.Filtering.Rule.*` (`ApplyFiltering` on `IQueryable`, operators, remaps) |
| Rule filter call | n/a (new) | `query.ApplyFiltering(filter)` then shared `PaginateAsync`. Nested / remap: `ApplyFiltering(filter, nestedFilter: true, remapFields)`. |
| Structured condition | n/a (new) | `FilterConditionDto`, `ConditionFilterExtensions.AddFilterCondition` / `GetLambdaExpression`; tuple operator field `ComparisonOperator`. |
| Nested path mapping | n/a (new) | `[NestedPathMapping("Customer_Name")]`; path separator `FilterProtocol.NESTED_PATH_SEPARATOR` (`_`). |
| Equality operator | n/a (new) | Protocol token `equal`; `OperatorEnum.Equal`; same word as `Expression.Equal`. |

**Action:** optional new surface. Call `ApplyFiltering` on the query, then sort and page with `PaginateAsync` or `ApplySorting` + `ApplyPaging`. Nested columns and label→id remap use the same method with `nestedFilter: true`. Map a DTO property to a nested path with `[NestedPathMapping]`. Existing pagination/sort hosts keep working after the namespace updates above.

### Sorting names

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| Sort entry point | `ApplyOrdering` (`OrderingExtension` / `OrderingExtensions`) | `ApplySorting` (`SortingExtensions`) |
| Default sort attribute | `[Sort]` | `[DefaultSort]` |
| `SortingDto` property | `SortColumnName` | `SortPropertyName` |
| `[SortBy]` property names | `Names` | `PropertyNames` |

**Action:** replace `ApplyOrdering` with `ApplySorting`. Rename `[Sort]` to `[DefaultSort]`. Send `sortPropertyName` instead of `sortColumnName`. `[SortBy]`, `[RequiredSort]`, and `[NoSort]` stay; `[SortBy]` now exposes `PropertyNames`.

### Pagination query names

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| Grid query base | `PaginatedItemsQuery<TResult>` / `PaginatedItemsQuery<TFilter, TResult>` | `PaginatedQuery<TResult>` / `PaginatedQuery<TFilter, TResult>` |
| Paging validator | `PaginatedItemsQueryValidator` | `PaginatedQueryValidator` |

**Action:** inherit host grid queries from `PaginatedQuery<TFilter, TResult>` (or `PaginatedQuery<TResult>`) in `Cross.DataFilter.CQRS`. Register `PaginatedQueryValidator` where the old validator type was used.

### Cross.CQRS package split

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| `Cross.DataFilter` NuGet dependency | `Cross.CQRS` **10.1.3** / **12.0.0** | none; EF Core per TFM only |
| Query bases, validators, `AutoCompleteQueryHandler` | same `Cross.DataFilter` package | NuGet `Cross.DataFilter.CQRS` |
| Host Cross.CQRS version | via `Cross.DataFilter` | via `Cross.DataFilter.CQRS` (**12.0.0**) |
| `AutoCompleteQueryHandler` | `<TQuery, TFilter>`, `GetQuery(TFilter filter)` | `<TQuery>`, `GetQuery(TQuery query)` |
| `GroupedAutoCompleteQueryHandler` | not in 2.0.4 | `<TQuery, TKey, TValue>`, `GetQuery(TQuery query)` |

**Action:** Cross.CQRS hosts install `Cross.DataFilter.CQRS` together with `Cross.DataFilter`. Hosts that only call `ApplyFiltering` / `ApplySorting` / `PaginateAsync` keep `Cross.DataFilter` and do not need Cross.CQRS. Autocomplete hosts inherit `AutoCompleteQueryHandler<TQuery>` and implement `GetQuery(TQuery query)`, reading `query.Filter` on the query. Grouped IQueryable hosts inherit `GroupedAutoCompleteQueryHandler<TQuery, TKey, TValue>` the same way.

### EF Core package

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| Target frameworks | `net8.0` | `net6.0`, `net7.0`, `net8.0`, `net9.0`, `net10.0`, `net11.0` |
| `Microsoft.EntityFrameworkCore` (`config.nuspec` dependency) | **8.0.8** | per TFM: **6.0.36** / **7.0.20** / **8.0.31** / **9.0.23** / **10.0.16** / **11.0.1** |

**Action:** restore the EF Core version that matches the host TFM major. A `net8.0` host keeps **8.0.31** or a compatible later **8.0.x** patch. The published nuspec lower bound now matches the library `PackageReference` for that TFM.

### Sort aliases and ASP.NET Core

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| Sort column alias | CLR name, `[JsonPropertyName]`, or `[BindProperty]` | CLR name or `[JsonPropertyName]` |
| ASP.NET Core dependency | NuGet `Microsoft.AspNetCore.Mvc.Core` **2.3.0** | none |

**Action:** send `sortPropertyName` as the entity property name or its `[JsonPropertyName]`. If a host sorted by a `[BindProperty(Name = "...")]` alias, switch that alias to `[JsonPropertyName]` or the property name. The package no longer pulls ASP.NET Core.

### License

| Area | Was (2.0.4) | Now (3.0.0) |
|---|---|---|
| `LICENSE.md` | MIT | Apache-2.0 |
| `config.nuspec` `license` | `MIT` | `Apache-2.0` |

**Action:** review Apache-2.0 terms before restoring this package. `LICENSE.md` and the published nuspec `license` expression now match.

---

## From 1.0.1 to 2.0.0

Release: [v2.0.0](https://github.com/denis-peshkov/Cross.DataFilter/releases/tag/v2.0.0).

### Core dependency

| Area | Was (1.0.x) | Now (2.0.0) |
|---|---|---|
| Cross.CQRS | **10.1.3** | **12.0.0** (csproj + `config.nuspec`) |

**Action:** upgrade the host to Cross.CQRS **12.0.0** before restoring this package.

### Query base types

| Area | Was (1.0.x) | Now (2.0.0) |
|---|---|---|
| `PaginatedItemsQuery*` | `abstract class` | `abstract record` |
| `AutoCompleteQuery` | `abstract class` | `abstract record` |
| `AutoCompleteQuery<TFilter>` | `class` | `abstract record` |

**Action:** change host query types that inherit these bases to `record` (typically `sealed record`) and keep constructor forwarding to `(page, pageSize, sorting, filter)` / `(page, pageSize, filter)`.

### EF Core package

| Area | Was (1.0.x) | Now (2.0.0) |
|---|---|---|
| `Microsoft.EntityFrameworkCore` (csproj) | **8.0.8** | **8.0.31** |
| `Microsoft.EntityFrameworkCore` (`config.nuspec` dependency) | **8.0.8** | **8.0.8** (still; align with csproj before publish) |

**Action:** restore against a compatible EF Core **8.0.x**. Prefer aligning the host with **8.0.31** when consuming a build compiled against that patch. Treat the nuspec dependency as the published lower bound until it is bumped.

### License file

| Area | Was (1.0.x) | Now (2.0.0) |
|---|---|---|
| License file | `LICENSE` | `LICENSE.md` (Apache-2.0) |

**Action:** update links that pointed at `LICENSE`. Package `license` metadata in `config.nuspec` must match `LICENSE.md` (`Apache-2.0`).
