# Cross.DataFilter — open backlog (`TO-DO`)

Нерешённые пункты вне дельты version plan + кросс-версионные принятые trade-off’ы.

**Id high-water (не переиспользовать ≤):** `C0` `H13` `M7` `L4`

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

---

## Средний (противоречия / баги контрактов)

---

## Низкий (техдолг / несогласованности)

---

## Принято (осознанный trade-off)

- Git tags: только stable SemVer с `master` / `release/*` / `hotfix/*` (никогда с `dev`; без pre-release suffix). NuGet push на `master`/`release/*`/`hotfix/*` (и при необходимости pre-release с других веток по CI).
- SemVer только через `GitVersion.yml` (без CI override / matrix fallback).
- Maintainer kit (`.cursor` rules/skills/triage, CONTRIBUTING) — часть репозитория, не NuGet.
- Канон release notes — `docs/CHANGELOG.md` (корневой `ReleaseNotes.md` не вести).
- CHANGELOG целевой версии — dated `## vX.Y.Z` до git tag / GitHub Release (не `Unreleased`).
- TFM библиотеки: `net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`.
- Solution format: `Cross.DataFilter.slnx` (не `Cross.DataFilter.sln`).
- CI: `.github/workflows/dotnet.yml`, `.github/workflows/branch-policy.yml`, `.github/workflows/breaking-gate.yml`, `.github/workflows/backmerge-master-to-dev.yml`, `.github/workflows/triage.yml`.
- Лицензия исходников — Apache-2.0 в `LICENSE.md`; `config.nuspec` `license` должен совпадать (`Apache-2.0`).
- Query base types — `abstract record` (`PaginatedQuery*`, `AutoCompleteQuery*`) for Cross.CQRS / MediatR-friendly records; they ship in `Cross.DataFilter.CQRS`.
- Публичные namespace split (`Pagination` / `Sorting` / `Filtering.Rule`) и пакет `Cross.DataFilter.CQRS` — осознанный breaking; миграция в `docs/BREAKING.md`.
- Remap `MappedPath` равен **полному** mapped path включая `_To_` (как в `Filtering/Rule/README.md` и `FilterExtensions`).
- `GroupedAutoCompleteResult<TKey, TValue>` и строка `GroupedItemDto<TKey, TValue>` остаются публичным контрактом grouped autocomplete; query-envelope `GroupedAutoCompleteQuery*` и `GroupedAutoCompleteQueryHandler` живут в Cross.DataFilter.CQRS. Remote/in-memory grouped flows остаются в host handler.
- Пустой client sorting: сначала `[DefaultSort]`, иначе `Id` Asc, если свойство `Id` есть — стабильный `Skip`/`Take`.
