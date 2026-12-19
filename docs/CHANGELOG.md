# Changelog — Cross.DataFilter

Published versions: [GitHub Releases](https://github.com/denis-peshkov/Cross.DataFilter/releases).

---

## v3.0.0 — 19 Dec 2026

### Breaking / API

- Moved public pagination types to `Cross.DataFilter.Pagination.*` and sorting types to `Cross.DataFilter.Sorting.*`.
- Renamed `OrderingExtension` / `ApplyOrdering` to `SortingExtensions` / `ApplySorting`, matching the `Sorting` namespace and `SortingDto`.
- Renamed `[Sort]` to `[DefaultSort]`, `SortingDto.SortColumnName` to `SortPropertyName`, and `[SortBy].Names` to `PropertyNames`.
- Renamed grouped autocomplete types: `AutoCompleteItemDto<TKey, TValue>` → `GroupedItemDto<TKey, TValue>`, `AutoCompleteGroupedResult<TKey, TValue>` → `GroupedAutoCompleteResult<TKey, TValue>`.
- Added rule-based filtering under `Cross.DataFilter.Filters.Rule.*` (`ApplyFilter` extension, operators, remaps). Nested paths use `nestedFilter: true` and `[NestedPathMapping]`.
- Rule filtering is query extensions only: sort and page with shared `PaginateAsync`.
- Removed README `AddCrossDataFilter()` setup. Hosts call query extensions directly.
- Dropped `[BindProperty]` sort aliases and the ASP.NET Core dependency (`Microsoft.AspNetCore.Mvc.Core` **2.3.0**). Sort columns still match the CLR property name and `[JsonPropertyName]`. The published nuspec no longer lists `Microsoft.AspNetCore.Mvc.Core`.
- Consumer notes: `docs/BREAKING.md` **From 2.0.4 to 3.0.0**.

### Library

- Added Rule `FilterExtensions` / helpers, `ConditionFilterExtensions`, `FilterFieldExtensions`, and `CollectionFilterExtensions`.
- Multi-target `net6.0`, `net7.0`, `net8.0`, `net9.0`, `net10.0`, and `net11.0`. Each TFM depends on the matching EF Core major; `net8.0` stays on **8.0.31**.
- Pack `config.nuspec` description, tags, and releaseNotes match the current filter/sort/page surface and TFMs.
- Removed commented `_REMOVE_Pagination` placeholders from the library tree.
- Refined `ApplySorting` / pagination helpers after the folder split.
- `AutoCompleteQuery` implements `IHasPaging`, matching `PaginatedItemsQuery`.
- Aligned pack `config.nuspec` `Microsoft.EntityFrameworkCore` dependency with the csproj (**8.0.31**).
- String sort keys stay null instead of calling `ToLower` on a missing value.
- Nested and `[JsonPropertyName]` sort paths resolve by segments; an unknown `[SortBy]` segment throws immediately.
- `[RequiredSort]` is always appended after client/`[DefaultSort]` columns.
- Condition `GetLambdaExpression` walks dotted property paths; `IsEmpty` does not convert a null comparison value.
- Nested path filters resolve `T[]` element types. An empty remap match returns no rows; several remap ids combine with OR.
- Pagination offset uses `long`; an offset past `int.MaxValue` returns an empty page.
- `PaginatedItemsQueryValidator` validates `page` and `pageSize` independently.

### Tests

- Updated pagination tests for the new handler namespaces.
- Added coverage that sorting still accepts `[JsonPropertyName]` aliases after `[BindProperty]` matching was removed.
- Added coverage that `AutoCompleteQuery` exposes paging through `IHasPaging`.
- Added coverage that `ApplyFilter` applies Rule filters on the query and leaves sorting/paging to `PaginateAsync`.
- Tests now mirror library folders (`Filters`, `Pagination`, `Sorting`).
- Added coverage for rule operators, collection/field helpers, condition filters, and ordering fallbacks.

### Documentation

- README and consumer docs: Apache-2.0 license, CONTRIBUTING moved to `docs/`.
- Added Rule filter guide and `docs/BREAKING.md` section for the namespace split.
- Added `Cross.DataFilter/Pagination/README.md` for paging, `IHasPaging`, and autocomplete.
- Rule docs: handlers call `ApplyFilter` then sort and page with shared `PaginateAsync`.

### Repository tooling

- Maintainer kit: Cursor skills/rules, CodeRabbit config, triage, GitVersion/changelog helpers.
- CI: breaking-gate script and `.github` metadata refresh.

### Versioning

- `GitVersion.yml` `next-version: 3.0.0`.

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
