Ниже — **проблемы внутри библиотеки**, по уровню критичности. Аудит по дельте ветки относительно базовой ветки (обычно `master`).

> **Версия:** `3.0.0` · **ветка:** `dev` · **база:** `origin/master` (`v2.0.4`) · **дата:** `2026-12-22`
>
> **Релиз (если есть):** https://github.com/denis-peshkov/Cross.DataFilter/releases/tag/v3.0.0
>
> **Легенда:** ⬜ open · ✅ done · 🟨 partial / принято · ❌ blocker
>
> **Предыдущий план:** [`docs/RELEASE-PLAN-2.0.0.md`](RELEASE-PLAN-2.0.0.md)
>
> Дельта: `origin/master...HEAD` — **71** коммит · **144** файла · **+7796 / −1298**. Open: C0 H0 M1 L0.

**CodeRabbit:**
- `2026-12-18` · log `.cursor/skills/coderabbit/.cache/cr-dev-vs-origin-master-all-20261218-231034.jsonl` · 15 findings (C 0 Critical, M 10 Major, m 5 Minor) → Open: C0 H0 M1 L0.
- `2026-12-21` · log `.cursor/skills/coderabbit/.cache/cr-dev-vs-origin-master-all-20261221-113749.jsonl` · 5 findings (C 0 Critical, M 5 Major, m 0 Minor) → Open: C0 H0 M1 L0.
- `2026-12-22` · log `.cursor/skills/coderabbit/.cache/cr-dev-vs-origin-master-all-20261222-213502.jsonl` · 4 findings (C 0 Critical, M 3 Major, m 1 Minor) → Open: C0 H0 M1 L0.

**PR:** [#4](https://github.com/denis-peshkov/Cross.DataFilter/pull/4) (`BREAKING:` split public namespaces and add rule-based filtering).

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

---

## Средний (противоречия / баги контрактов)

### M8. CONTRIBUTING one PR splits docs and CI

⬜ `docs/CONTRIBUTING.md` («One PR rule») требует дробить library + tests → docs → CI. Связанные README / CHANGELOG / BREAKING и CI того же feature/fix должны оставаться в одном PR; правило — одна фича или один фикс, без drive-by.

---

## Низкий (техдолг / несогласованности)

---

## Принято (осознанный trade-off)

- SemVer только через `GitVersion.yml` (`next-version: 3.0.0`).
- Maintainer kit (`.cursor` rules/skills/triage, CONTRIBUTING) — часть репозитория, не NuGet.
- CHANGELOG целевой версии — dated `## vX.Y.Z` до git tag / GitHub Release (не `Unreleased`).
- TFM библиотеки и тестов: `net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`.
- Публичные namespace split (`Pagination` / `Sorting` / `Filtering.Rule`) — осознанный breaking этой дельты; миграция в `docs/BREAKING.md`.
- Remap `MappedPath` равен **полному** mapped path включая `_To_` (как в `Filtering/Rule/README.md` и `FilterExtensions`).
- `GroupedAutoCompleteResult<TKey, TValue>` и строка `GroupedItemDto<TKey, TValue>` остаются публичным контрактом grouped autocomplete; `GroupedAutoCompleteQueryHandler` закрывает IQueryable-сценарий, remote grouped flow остаётся в host.
- Пустой client sorting: сначала `[DefaultSort]`, затем `[RequiredSort]`; если `Id` есть и ещё не в сортировке — `Id` Asc, чтобы `Skip`/`Take` оставался стабильным.
- Лицензия пакета и исходников — Apache-2.0 (`LICENSE.md` + nuspec).
- CI: `.github/workflows/dotnet.yml`, `.github/workflows/branch-policy.yml`, `.github/workflows/breaking-gate.yml`, `.github/workflows/backmerge-master-to-dev.yml`, `.github/workflows/triage.yml`.

---

## Закрыто (проверено в коде)

| # | Суть |
|---|---|
| ✅ Namespace split | `Dtos`/`Handlers` → `Pagination.*`, sort types → `Sorting.*` |
| ✅ Rule filter API | `Filtering.Rule` + `ApplyFiltering` / nested / remap + Rule README |
| ✅ #M1 `_REMOVE_Pagination` | Каталог удалён из product tree (leftover 2.0.0) |
| ✅ #L1 LICENSE badge | README badge ведёт на `LICENSE.md` (leftover 2.0.0) |
| ✅ #H7 CollectionName full path | dismissed: контракт — полный path `_To_`, код и Rule README совпадают |
| ✅ CHANGELOG 3.0.0 | Секция `## v3.0.0` через `update-changelog.mjs`, bullets уточнены |
| ✅ BREAKING 2.0.4→3.0.0 | TOC + секция namespace / sorting / TFM / license; PR #4 |
| ✅ #H1 nuspec EF Core | per-TFM EF Core в `config.nuspec` совпадает с csproj |
| ✅ #L1 grouped DTOs | dismissed: `GroupedAutoCompleteResult` нужен как публичный контракт |
| ✅ #L2 Id Asc fallback | dismissed: пустой sorting → `[DefaultSort]`, иначе `Id` Asc |
| ✅ #M1 IDataFilterService filter-only | Сервис снят; host зовёт `ApplyFiltering` затем `PaginateAsync` |
| ✅ #M2 Rule docs | README / Rule / Pagination описывают query extensions + общий Pagination |
| ✅ Rule filter extensions | `IDataFilterService` / `DataFilterService` сняты |
| ✅ Remove empty AddCrossDataFilter | Пустой DI-метод и упоминания сняты |
| ✅ Rename Rule filter types | `FilterConditionDto`, `ConditionFilterExtensions`, `nestedFilter`, `[NestedPathMapping]` |
| ✅ Sorting API names | `ApplySorting`, `[DefaultSort]`, `SortPropertyName`, `[SortBy].PropertyNames` |
| ✅ Multi-TFM net6–net11 | Library + Tests + nuspec groups |
| ✅ License Apache-2.0 | `LICENSE.md` и nuspec; BREAKING 2.0.4→3.0.0 |
| ✅ #H2 resolve-target-version no stable tag | без `vX.Y.Z` → `from_version=0.0.0` |
| ✅ #H3 breaking-gate merge-base on shallow fetch | нет merge-base → fail |
| ✅ #H4 GetLambdaExpression dotted path | `Address.City` по сегментам |
| ✅ #H5 remap no match | пустой remap → `Where(_ => false)` |
| ✅ #H6 remap EQUAL OR | несколько destination id через `OrElse` |
| ✅ #H8 Sort string ToLower null-guard | null ключ остаётся null |
| ✅ #H9 Nested sort path by segments | полный CLR path |
| ✅ #H10 RequiredSort always appended | `[RequiredSort]` после client/`[DefaultSort]` |
| ✅ #M3 GetLambdaExpression IsEmpty | `IsEmpty` без convert null |
| ✅ #M4 Nested filter on arrays | `T[]` через `GetElementType()` |
| ✅ #M6 SortBy unknown segment | неизвестный сегмент бросает |
| ✅ #M7 TO-DO open format | dismissed: open-секции пустые `---` |
| ✅ #M5 Pagination offset overflow | `long` offset; > `int.MaxValue` → пустая страница |
| ✅ Independent page/pageSize validation | validator проверяет поля независимо |
| ✅ Tests 6 TFM | `dotnet test` Cross.DataFilter.Tests — 142 passed на каждом TFM |
| ✅ #H11 Rule operator exact token | token после `-|-`; value не выбирает оператор |
| ✅ #H12 Inclusive compare tokens | `greaterThanOrEqual` / `lessThanOrEqual` → `>=` / `<=` |
| ✅ #H13 Nested sort null intermediate | null навигация → null-ключ, без NRE |
| ✅ #L3 TO-DO Принято CI | dismissed: TO-DO «Принято» не трогать mid-release; список CI — в «Принято» этого плана, sync на finalize |
| ✅ #L4 CHANGELOG v2.0.1–v2.0.4 | dated-секции по GitHub Releases между `v3.0.0` и `v2.0.0` |
| ✅ #H14 DefaultSort Id tie-breaker | `ApplySorting` добавляет `Id` Asc, если `Id` есть и ещё не отсортирован |

---

## Что в библиотеке уже нормально

- Pagination / autocomplete handlers остаются CQRS query entry-point’ами.
- Явный filter path описан в `Filtering/Explicit/README.md`; Rule — в `Filtering/Rule/README.md`.
- Pack: `Cross.DataFilter/config.nuspec` с группами net6–net11 + CI.
- Публичные имена сортировки и rule filter совпадают с README / BREAKING.

---

## Приоритет фиксов

1. **#M8** — one PR в CONTRIBUTING: docs/CI того же изменения в том же PR.

Кросс-версионный backlog: [`TO-DO.md`](TO-DO.md).
