# Cross.DataFilter — open backlog (`TO-DO`)

Нерешённые пункты вне дельты version plan + кросс-версионные принятые trade-off’ы.

**Id high-water (не переиспользовать ≤):** `C0` `H1` `M2` `L2`

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

### H1. nuspec EF Core отстаёт от csproj

`Cross.DataFilter/config.nuspec` держит `Microsoft.EntityFrameworkCore` **8.0.8**, а csproj — **8.0.31**. Несовпадение уже было на `master`; leftover предыдущего version plan.

---

## Средний (противоречия / баги контрактов)

- `M1` — `IDataFilterService` → filter-only: убрать `GetFiltered(… page …)`, `GetFilteredPaginated`, `GetPaginated`; page/sort в handler через общий `PaginateAsync` / `ApplyOrdering`+`ApplyPaging`.
- `M2` — После `M1`: подчистить README / docs под Rule = только rule-filter + общий Pagination.

---

## Низкий (техдолг / несогласованности)

- `L1` — Удалить неиспользуемые `AutoCompleteItemDto` + `AutoCompleteGroupedResult` (нет handler/pipeline), если grouped autocomplete не планируется.
- `L2` — Убрать магический `Id` Asc fallback в `ApplyOrdering` при пустом sorting; дефолт только через `[Sort]` / явный sorting клиента.

---

## Принято (осознанный trade-off)

- Git tags: только stable SemVer с `master` / `release/*` / `hotfix/*` (никогда с `dev`; без pre-release suffix). NuGet push на `master`/`release/*`/`hotfix/*` (и при необходимости pre-release с других веток по CI).
- SemVer только через `GitVersion.yml` (без CI override / matrix fallback).
- Maintainer kit (`.cursor` rules/skills/triage) — часть репозитория, не NuGet.
- Канон release notes — `docs/CHANGELOG.md` (корневой `ReleaseNotes.md` не вести).
- CHANGELOG целевой версии — dated `## vX.Y.Z` до git tag / GitHub Release (не `Unreleased`).
- TFM библиотеки: `net8.0` до отдельного product decision о multi-targeting.
- Solution format: `Cross.DataFilter.slnx` (не `Cross.DataFilter.sln`).
- CI в этом репозитории сейчас — только `.github/workflows/dotnet.yml` (branch-policy / back-merge workflows пока нет).
- Лицензия исходников — Apache-2.0 в `LICENSE.md`; `config.nuspec` `license` должен совпадать (`Apache-2.0`).
- Query base types — `abstract record` (`PaginatedItemsQuery*`, `AutoCompleteQuery*`) for Cross.CQRS / MediatR-friendly records.
