# Contributing to Cross.DataFilter

Thank you for your interest in the project.

## Quick links

- [Report an issue](https://github.com/denis-peshkov/Cross.DataFilter/issues/new/choose)
- [Open PRs](https://github.com/denis-peshkov/Cross.DataFilter/pulls)
- [CI (.NET)](https://github.com/denis-peshkov/Cross.DataFilter/actions/workflows/dotnet.yml)
- [SonarCloud](https://sonarcloud.io/summary/new_code?id=Cross.DataFilter)
- [NuGet](https://www.nuget.org/packages/Cross.DataFilter/)
- [README](../README.md)
- [Release notes](CHANGELOG.md)
- Breaking changes: [`docs/BREAKING.md`](BREAKING.md)
- Open backlog: [`docs/TO-DO.md`](TO-DO.md)
- Sibling core library: [Cross.CQRS](https://github.com/denis-peshkov/Cross.CQRS)
- CQRS query package: [`Cross.DataFilter.CQRS`](../Cross.DataFilter.CQRS/README.md)
- Filter guides: [`Filtering/Explicit`](../Cross.DataFilter/Filtering/Explicit/README.md), [`Filtering/Rule`](../Cross.DataFilter/Filtering/Rule/README.md)
- Pagination / autocomplete: [`Pagination`](../Cross.DataFilter/Pagination/README.md)

---

## What is Cross.DataFilter?

**Cross.DataFilter** is a NuGet library for EF Core hosts. **Cross.DataFilter.CQRS** adds [Cross.CQRS](https://github.com/denis-peshkov/Cross.CQRS) query bases:

- paginated queries (`PaginatedQuery*` / `PaginatedQueryWithTotals*` in Cross.DataFilter.CQRS, `PaginatedResult` / `PaginatedResultWithTotals`) and `PaginateAsync`;
- autocomplete queries (`AutoCompleteQuery*` / `GroupedAutoCompleteQuery*` in Cross.DataFilter.CQRS, result DTOs);
- attribute-driven sorting (`SortingDto`, `[DefaultSort]` / `[RequiredSort]` / `[SortBy]` / `[NoSort]`, `ApplySorting`): ordered multi-sort, each field with its own `Asc` / `Desc`; nested reference paths such as `User.Profile.LastName`; `SortingDto` is turned into `IQueryable` expressions so EF Core can translate `ORDER BY`;
- **Explicit** filtering (host `Where` on `query.Filter`) and **Rule** filtering (`ApplyFiltering`, `value-|-rule` protocol, optional remap / nested paths): nested references such as `User.Address.City` and collection paths such as `Order.Items[].Product.Category`.

Public namespaces after the folder split: `Cross.DataFilter.Pagination.*`, `Cross.DataFilter.Sorting.*`, `Cross.DataFilter.Filtering.Rule.*`, `Cross.DataFilter.CQRS`. Shared sorting/pagination stay outside the filter engines.

Supported TFMs: **net6.0**, **net7.0**, **net8.0**, **net9.0**, **net10.0**, **net11.0**. `Cross.DataFilter` depends on EF Core matching the TFM major (**6.0.36** / **7.0.20** / **8.0.31** / **9.0.23** / **10.0.16** / **11.0.1**). `Cross.DataFilter.CQRS` also depends on Cross.CQRS **12.0.0** and the same `Cross.DataFilter` version.

Consumers send queries through MediatR (`IMediator` / `ISender`) after registering Cross.CQRS in the host.

---

## How you can help

| Type | Examples |
|---|---|
| **Report** | Bug with repro steps, expected/actual behavior, package version |
| **Fix** | Pagination / sort / autocomplete / rule-filter regression, validator bug, packing mismatch |
| **Build** | New filter/sort helper, tests, docs |
| **Review** | PR review, especially public query base types, filter contracts, and packaging |
| **Document** | README, filter READMEs, `docs/CHANGELOG.md`, `docs/BREAKING.md`, release plans |

---

## Development principles

### Public surface is a contract

`PaginatedQuery*`, `AutoCompleteQuery*`, Rule `ApplyFiltering` extension, public DTOs / attributes / extensions, and documented host usage are contracts for NuGet consumers. Breaking changes require an entry in `docs/BREAKING.md` only (`config.nuspec` `releaseNotes` links there and must not duplicate the list).

### Minimal diff

Do not mix refactoring, formatting untouched files, and a feature in one PR. Drive-by changes belong in a separate PR.

### Repository conventions

- `.editorconfig` — style source (**LF**; **UTF-8 BOM** and 4 spaces for `.cs` / `.csproj` / `.slnx`).
- Prefer `GlobalUsings.cs` with `global using` directives (no local `using` in type files). Library and test projects use `ImplicitUsings` = `disable`.
- New `.cs` / `.csproj` / `.sln` / `.slnx` files — **UTF-8 with BOM**.
- Tests — **NUnit** + FluentAssertions (+ Moq/Bogus as needed); method names `Given[X]_When[Y]_Then[Z]` (no `Async` suffix on the test name); `[TestCategory]` `Unit` / `Integration` as in existing tests; add/update tests with behavior changes.
- Library awaits: `ConfigureAwait(false)` where CA2007 applies; tests may differ (see `.editorconfig`).

---

## In scope / out of scope

### In scope

- `Cross.DataFilter/` — library (`Pagination/`, `Sorting/`, `Filtering/Explicit`, `Filtering/Rule`);
- `Cross.DataFilter.CQRS/` — Cross.CQRS query bases, validators, autocomplete and grouped autocomplete handlers;
- `Cross.DataFilter.Tests/` — unit / integration tests for `Cross.DataFilter`;
- `Cross.DataFilter.CQRS.Tests/` — unit / integration tests for `Cross.DataFilter.CQRS`;
- `README.md`, filter READMEs, CQRS README, `docs/CHANGELOG.md`, `docs/BREAKING.md`, `Cross.DataFilter/config.nuspec`, `Cross.DataFilter.CQRS/config.nuspec`;
- CI: `.github/workflows/dotnet.yml`, `.github/workflows/branch-policy.yml`, `.github/workflows/breaking-gate.yml`, `.github/workflows/backmerge-master-to-dev.yml`, `.github/workflows/triage.yml`.

### Out of scope (without maintainer discussion)

- Changes that belong in **Cross.CQRS** core (`AddCQRS`, FluentValidation scan, core license behavior, request/result filters);
- Large architecture refactors “for aesthetics”;
- New external dependencies without a strong reason;
- Consumer-breaking changes without a `docs/BREAKING.md` entry;
- Secrets, keys, `.env` in commits.

---

## Branches and releases

```
feature/* ──┐
fix/*     ──┼── PR ──► dev ── merge ──► master ──► NuGet + git tag
chore/*   ──┘                              ▲
                                           │
                                 release/* / hotfix/* (owner only)
```

| Branch | Purpose | Who |
|---|---|---|
| `master` | Stable release; GitVersion, **stable** git tag (`vX.Y.Z`), NuGet push | **Owner only** — direct push and PRs |
| `release/*` | Release preparation; NuGet (may be `-preview.*`); **no** automatic `v*` git tag | **Owner only** — branch creation and push |
| `hotfix/*` | Urgent production patches; NuGet; **no** automatic `v*` git tag | **Owner only** — branch creation and push |
| `dev` | Feature integration; NuGet pre-release (`-dev.*`); **never** creates git tags | **Default PR target** for all contributors |
| `feature/*` | New functionality (build/test only — no tag/NuGet) | Contributors |
| `fix/*` | Bug fixes (build/test only — no tag/NuGet) | Contributors |
| `chore/*` | CI, deps, docs-only, maintenance (no tag/NuGet) | Contributors |

CI creates git tags only for **stable** `X.Y.Z` (no `-` in `semVer`) on **`master`**. **`dev` never creates git tags**; it may still push NuGet pre-release packages. `release/*` and `hotfix/*` may push NuGet packages; they do not auto-create `v*` tags.

**Access rules (project policy):**

- Contributors open PRs **only into `dev`** from `feature/*`, `fix/*`, or `chore/*`.
- PRs targeting **`master`** — repository owner only (`denis-peshkov`).
- Pushing to **`master`**, **`release/*`**, or **`hotfix/*`** — owner only.
- Release merge `dev` → `master`, tags, and NuGet publish — maintainer step after the release checklist.
- CI today: `.github/workflows/dotnet.yml` (build, test, SonarCloud, pack, tag on `master`, NuGet push on `master` / `release/*` / `hotfix/*` / `dev`), `.github/workflows/branch-policy.yml` (owner-only PRs/pushes to `master`/`release/*`/`hotfix/*`), `.github/workflows/breaking-gate.yml` (consumer-breaking PRs: CI adds `breaking-changes`, blocks until owner adds `breaking-approved`), `.github/workflows/backmerge-master-to-dev.yml` (owner `TAGTOKEN` back-merge; bootstraps `dev` if missing), and `.github/workflows/triage.yml` (optional Cursor triage; needs `CURSOR_API_KEY`).

Versioning: **GitVersion** (`GitVersion.yml`). `dev` is pre-release (`-dev.N`), not a release branch.

---

## Branch naming

Prefix + kebab-case description:

| Prefix | When |
|---|---|
| `feature/` | New functionality |
| `fix/` | Bug fix |
| `chore/` | CI, deps, docs-only, maintenance |
| `release/` | Release preparation (owner) |
| `hotfix/` | Urgent production patch (owner) |

Examples:

```
release/3.0.0-rule-filter
hotfix/nuget-pack-path
feature/nested-property-sorting
fix/pagination-total-count
chore/editorconfig-and-docs
```

---

## Commit messages

Use **clear English** messages in imperative/descriptive style:

```
Add nested property sorting tests
Fix PaginatedQuery validator for empty page size
Update README Quick Start for sealed record queries
```

For breaking changes, explicitly include `BREAKING:` in the commit body or PR title/description.

`docs/CHANGELOG.md` is maintained by maintainers before release (not a contributor checklist item).

---

## Pull request process

### 1. Preparation

```bash
git checkout dev
git pull origin dev
git checkout -b feature/short-description
```

### 2. Changes

- Follow existing folder layout (`Pagination/`, `Sorting/`, `Filtering/Explicit|Rule`, `Extensions/`, …).
- Do not touch unrelated files.
- Breaking change → `docs/BREAKING.md` only (nuspec keeps a link, not a duplicate list).

### 3. Tests (required)

See [Testing](#testing).

### 4. Open PR

- **Base branch:** `dev` (required for contributors)
- **Do not** open PRs into `master`, `release/*`, or `hotfix/*` unless you are the repository owner
- Description: what, why, how to verify (**English** — for GitHub history)
- Breaking consumer change → prefix the **PR title** with `BREAKING:`
- CI detects `BREAKING:` title and/or a `docs/BREAKING.md` diff, adds the `breaking-changes` label, and **fails** until the repository owner adds `breaking-approved` (a comment is not enough)

### 5. CI

Must pass:

- `.NET` workflow (`dotnet build` + `dotnet test` on `Cross.DataFilter.slnx`)
- `Breaking gate` when the PR is consumer-breaking (`BREAKING:` title and/or `docs/BREAKING.md` changed) — owner must add `breaking-approved`
- SonarCloud analysis when enabled on the workflow

### 6. Review and merge

After approval — merge into `dev`. Release to `master` and NuGet publish is a separate maintainer step.

### One PR rule

**One PR = one feature or one fix.** Keep related tests, documentation, and CI for that same change in the same PR. Split unrelated features, fixes, and drive-by refactors into separate PRs.

---

## Testing

### Local run

```bash
dotnet build Cross.DataFilter.slnx
dotnet test Cross.DataFilter.slnx
```

With coverage (OpenCover), as in CI:

```bash
dotnet test Cross.DataFilter.slnx \
  --collect:"XPlat Code Coverage" \
  --results-directory ./TestResults \
  -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover
```

### Pre-PR checklist

- [ ] Tests added/updated for changed behavior (`Given[X]_When[Y]_Then[Z]`; no `Async` suffix on the test name)
- [ ] `dotnet build` / `dotnet test` — green locally
- [ ] No secrets in code or test data
- [ ] README / filter READMEs / CQRS README / `docs/BREAKING.md` / package `config.nuspec` files updated when the public surface or packaging changes

---

## Documentation

| What changed | Update |
|---|---|
| Public API / host usage | `README.md`; Explicit / Rule guides under `Cross.DataFilter/Filtering/` |
| Breaking change for consumers | `docs/BREAKING.md` only (`config.nuspec` `releaseNotes` = link, no duplicate list) |
| Released behavior | **`docs/CHANGELOG.md` (maintainers, on release work)** and short `config.nuspec` `releaseNotes` (+ link to BREAKING) |
| Packaging / dependencies | `Cross.DataFilter/config.nuspec`, `Cross.DataFilter.CQRS/config.nuspec` |
| Release readiness | `docs/RELEASE-PLAN-*.md` |
| Deferred findings | `docs/TO-DO.md` |

---

## License

Code is under the [Apache License 2.0](../LICENSE.md). By contributing, you agree that your contributions are licensed under the same terms.

There is no separate CLA — merging a PR means agreement with the repository license.

---

## Questions?

- Bugs and features: [GitHub Issues](https://github.com/denis-peshkov/Cross.DataFilter/issues)
- Core CQRS / `AddCQRS` issues: [Cross.CQRS](https://github.com/denis-peshkov/Cross.CQRS/issues)

**Thank you for contributing to Cross.DataFilter.**
