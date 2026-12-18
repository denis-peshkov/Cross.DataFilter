Ниже — **проблемы внутри библиотеки**, по уровню критичности. Аудит по дельте ветки относительно базовой ветки (обычно `master`).

> **Версия:** `2.0.0` (published / closed) · **ветка:** `release/cross-cqrs-12` · **база:** `origin/master` (`v1.0.1`) · **дата:** `2026-09-19`
>
> **Релиз (если есть):** https://github.com/denis-peshkov/Cross.DataFilter/releases/tag/v2.0.0
>
> **Легенда:** ⬜ open · ✅ done · 🟨 partial / принято · ❌ blocker
>
> **Предыдущий план:** —
>
> Дельта: `origin/master...HEAD` — **2** коммита · **77** файлов · **+7910 / −48**. Open C/H/M/L пустые.

**CodeRabbit:**
- не запускался.

**PR:** —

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

- SemVer только через `GitVersion.yml` (`next-version: 2.0.0`; digits в имени `release/*` игнорируются).
- Query base types — `abstract record` (`PaginatedItemsQuery*`, `AutoCompleteQuery*`) под Cross.CQRS **12** / MediatR-friendly records.
- Maintainer kit (`.cursor` rules/skills/triage, CONTRIBUTING) — часть репозитория, не NuGet.
- CHANGELOG целевой версии — dated `## vX.Y.Z` до git tag / GitHub Release (не `Unreleased`).
- TFM библиотеки: `net8.0` (как в 1.x); multi-TFM не в этом релизе.

---

## Закрыто (проверено в коде)

| # | Суть |
|---|---|
| ✅ Cross.CQRS 12.0.0 | PackageReference + nuspec: `10.1.3` → `12.0.0` |
| ✅ Query types → record | `PaginatedItemsQuery` / `AutoCompleteQuery` (`class` → `abstract record`); tests/README — `sealed record` |
| ✅ EF Core csproj bump | `Microsoft.EntityFrameworkCore` `8.0.8` → `8.0.31` в csproj (nuspec — leftover H1) |
| ✅ GitVersion 2.0.0 | `next-version: 2.0.0`; branch config alignment |
| ✅ Maintainer kit | `.cursor` rules/skills/triage + CI workflow tweaks |
| ✅ README / samples | badges; Quick Start constructors под новый API |
| ✅ Consumer docs rewrite | `BREAKING` / `CHANGELOG` / `TO-DO` / version plan переписаны под Cross.DataFilter (убраны чужие Cross.CQRS.EF 9.x/10.x) |
| ✅ LICENSE.md | `LICENSE` → `LICENSE.md` (+ CONTRIBUTING) |

---

## Что в библиотеке уже нормально

- Публичный фокус пакета по-прежнему pagination / sorting / autocomplete поверх EF Core + Cross.CQRS.
- `PaginatedItemsQuery` / `AutoCompleteQuery` остаются entry-point’ами для host queries.
- Tests наследуют новые record-типы (`TestEntityPaginationQuery`).
- Pack по-прежнему через `Cross.DataFilter/config.nuspec` + CI.

---

## Приоритет фиксов

_(пусто — релиз `2.0.0` опубликован; открытый backlog → [`TO-DO.md`](TO-DO.md).)_
