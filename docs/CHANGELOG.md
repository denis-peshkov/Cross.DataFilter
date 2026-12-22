# Changelog — Cross.DataFilter

Published versions: [GitHub Releases](https://github.com/denis-peshkov/Cross.DataFilter/releases).

---

## v3.0.0 — 21 Dec 2026

### Breaking / API

- Moved public pagination types to `Cross.DataFilter.Pagination.*` and sorting types to `Cross.DataFilter.Sorting.*`.
- Moved query bases, validators, and `AutoCompleteQueryHandler` to NuGet `Cross.DataFilter.CQRS` (`Cross.DataFilter.CQRS` namespace). `Cross.DataFilter` no longer depends on Cross.CQRS. `AutoCompleteQueryHandler<TQuery>` implements `GetQuery(TQuery query)`; `TFilter` is no longer a handler type argument or a `GetQuery` parameter.
- Renamed `OrderingExtension` / `ApplyOrdering` to `SortingExtensions` / `ApplySorting`.
- Renamed `[Sort]` to `[DefaultSort]`, `SortingDto.SortColumnName` to `SortPropertyName`, and `[SortBy].Names` to `PropertyNames`.
- Renamed grouped autocomplete types: `AutoCompleteItemDto<TKey, TValue>` → `GroupedItemDto<TKey, TValue>`, `AutoCompleteGroupedResult<TKey, TValue>` → `GroupedAutoCompleteResult<TKey, TValue>`.
- Renamed `PaginatedItemsQuery*` to `PaginatedQuery*` and `PaginatedItemsQueryValidator` to `PaginatedQueryValidator`.
- Added rule-based filtering under `Cross.DataFilter.Filtering.Rule.*` (`ApplyFiltering`, operators, remaps). Nested paths use `nestedFilter: true` and `[NestedPathMapping]`.
- Structured conditions: `FilterConditionDto` and `ConditionFilterExtensions`. Equality uses `equal` / `OperatorEnum.Equal`, matching `Expression.Equal`.
- Rule filtering is query extensions only: sort and page with shared `PaginateAsync`.
- Removed README `AddCrossDataFilter()` setup. Hosts call query extensions directly.
- Dropped `[BindProperty]` sort aliases and the ASP.NET Core dependency (`Microsoft.AspNetCore.Mvc.Core`). Sort columns match the CLR property name and `[JsonPropertyName]`.
- Package license changed from MIT to Apache-2.0 (`LICENSE.md` and `config.nuspec`).
- Consumer notes: `docs/BREAKING.md` **From 2.0.4 to 3.0.0**.

### Library

- Added Rule `FilterExtensions` / helpers, `ConditionFilterExtensions`, `FilterFieldExtensions`, and `CollectionFilterExtensions`.
- Multi-target `net6.0`, `net7.0`, `net8.0`, `net9.0`, `net10.0`, and `net11.0`. Each TFM depends on the matching EF Core major (`6.0.36` / `7.0.20` / `8.0.31` / `9.0.23` / `10.0.16` / `11.0.1`).
- Pack `config.nuspec` description, tags, per-TFM dependencies, and releaseNotes match the current filter/sort/page surface.
- Removed commented `_REMOVE_Pagination` placeholders from the library tree.
- `AutoCompleteQuery` implements `IHasPaging`, matching `PaginatedQuery`.
- String sort keys stay null instead of calling `ToLower` on a missing value.
- Nested sort paths treat a null intermediate navigation as a null key instead of throwing.
- Nested and `[JsonPropertyName]` sort paths resolve by segments; an unknown `[SortBy]` segment throws immediately.
- `[RequiredSort]` is always appended after client/`[DefaultSort]` columns.
- When `Id` exists and was not already sorted, `ApplySorting` appends `Id` ascending so equal keys keep a stable page order.
- Condition `GetLambdaExpression` walks dotted property paths; `IsEmpty` does not convert a null comparison value.
- Nested path filters resolve `T[]` element types. An empty remap match returns no rows; several remap ids combine with OR.
- Pagination offset uses `long`; an offset past `int.MaxValue` returns an empty page.
- Rule operators use the exact token after `-|-`. Inclusive `greaterThanOrEqual` / `lessThanOrEqual` apply `>=` / `<=`; the value part of the cell does not select the operator.
- `PaginatedQueryValidator` validates `page` and `pageSize` independently.
- Added `GroupedAutoCompleteQueryHandler<TQuery, TKey, TValue>`. Hosts implement `GetQuery(TQuery query)` on `GroupedItemDto`; remote or in-memory grouped flows keep a custom handler.
- Package authors/copyright metadata updated.

### Tests

- Tests now live in `Cross.DataFilter.Tests` and `Cross.DataFilter.CQRS.Tests`, mirror library folders, and target the same TFMs as the libraries.
- Added coverage for rule operators, collection/field helpers, condition filters, nested paths, remaps, sorting fallbacks, paging overflow, and independent page/pageSize validation.

### Documentation

- README and consumer docs: Apache-2.0 license, CONTRIBUTING moved to `docs/`.
- Added Rule / Explicit / Pagination / Cross.DataFilter.CQRS guides and `docs/BREAKING.md` section for the namespace split, CQRS package, sorting names, TFMs, and license.

### Repository tooling

- Maintainer kit: Cursor skills/rules, CodeRabbit config, triage, GitVersion/changelog helpers.
- CI: breaking-gate script and `.github` metadata refresh.

### Versioning

- `GitVersion.yml` `next-version: 3.0.0`.

---

## v2.0.4 — 28 Sep 2026

### Documentation

- README license badge uses `cacheSeconds=3600`.
- CONTRIBUTING, the pull request template, and `docs/BREAKING.md` describe the MIT license. RPL and commercial-license references are removed.

### Repository tooling

- Removed the commercial-license contact link from the issue template.
- `docs/TO-DO.md` records MIT as the source license.

---

## v2.0.3 — 28 Sep 2026

### Documentation

- README license badge links to `LICENSE.md`.

---

## v2.0.2 — 28 Sep 2026

### License

- `LICENSE.md` is the MIT License (was RPL 1.5 with a commercial option).

---

## v2.0.1 — 28 Sep 2026

### Repository tooling

- Added `.github/workflows/breaking-gate.yml`: a consumer-breaking PR (`BREAKING:` title and/or a `docs/BREAKING.md` diff) gets the `breaking-changes` label and stays blocked until the repository owner adds `breaking-approved`.
- Added `breaking-changes` / `breaking-approved` labels and CONTRIBUTING notes for the gate.

---

## v2.0.0 — 19 Sep 2026

### Dependencies

- Bumped Cross.CQRS to **12.0.0** (`PackageReference` + `config.nuspec`).
- Bumped `Microsoft.EntityFrameworkCore` to **8.0.31** in the library csproj (pack `config.nuspec` dependency still lists **8.0.8** until aligned).

### Breaking / API

- `PaginatedItemsQuery*` and `AutoCompleteQuery*` are `abstract record` (was `class`); host queries should be `sealed record`.
- Consumer notes: `docs/BREAKING.md` **From 1.0.1 to 2.0.0**.

### Versioning

- `GitVersion.yml` `next-version: 2.0.0` and branch-config alignment.

### Tests

- Renamed test project `Cross.DataFilter.Tests` → `Cross.DataFilter.Tests` with `TestCategory` (`Unit` / `Integration`) on each `[Test]`.
- `TestEntityPaginationQuery` is `sealed record`; test project PropertyGroup / JWT package alignment.

### Documentation

- Added `docs/BREAKING.md`, `docs/CHANGELOG.md`, `docs/RELEASE-PLAN-2.0.0.md`, `docs/TO-DO.md`, `CONTRIBUTING.md`.
- README: badges and Quick Start samples for the record-based API.
- Solution file: `.sln` → `.slnx`.

### Repository tooling

- Maintainer kit: `.cursor` rules/skills/triage automation.
- CI: `.github/workflows/dotnet.yml` updates for the release branch.

---

## v1.0.1 — 6 Jul 2025

### Packaging

- Small NuGet packaging fix ([PR #1](https://github.com/denis-peshkov/Cross.DataFilter/pull/1)).

---

## v1.0.0 — 6 Jul 2025

### Library

- Initial public release of Cross.DataFilter (pagination, sorting, autocomplete helpers for EF Core + Cross.CQRS).
