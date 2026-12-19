Ниже — **проблемы внутри библиотеки**, по уровню критичности. Аудит по дельте ветки относительно базовой ветки (обычно `master`).

> **Версия:** `3.0.0` (closed) · **ветка:** `dev` · **база:** `origin/master` (`v2.0.4`) · **дата:** `2026-12-19`
>
> **Релиз (если есть):** https://github.com/denis-peshkov/Cross.DataFilter/releases/tag/v3.0.0
>
> **Легенда:** ⬜ open · ✅ done · 🟨 partial / принято · ❌ blocker
>
> **Предыдущий план:** [`docs/RELEASE-PLAN-2.0.0.md`](RELEASE-PLAN-2.0.0.md)
>
> Дельта: `origin/master...HEAD` — **41** коммит · **115** файлов · **+5916 / −971**. Open C/H/M/L пустые.

**CodeRabbit:**
- `2026-12-18` · log `.cursor/skills/coderabbit/.cache/cr-dev-vs-origin-master-all-20261218-231034.jsonl` · 15 findings (C 0 Critical, M 10 Major, m 5 Minor) → Open C/H/M/L пустые.

**PR:** [#4](https://github.com/denis-peshkov/Cross.DataFilter/pull/4) (`BREAKING:` split public namespaces and add rule-based filtering).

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

- SemVer только через `GitVersion.yml` (`next-version: 3.0.0`).
- Maintainer kit (`.cursor` rules/skills/triage, CONTRIBUTING) — часть репозитория, не NuGet.
- CHANGELOG целевой версии — dated `## vX.Y.Z` до git tag / GitHub Release (не `Unreleased`).
- TFM библиотеки: `net6.0;net7.0;net8.0;net9.0;net10.0;net11.0`.
- Публичные namespace split (`Pagination` / `Sorting` / `Filters.Rule`) — осознанный breaking этой дельты; миграция в `docs/BREAKING.md`.
- Remap `MappedPath` равен **полному** mapped path включая `_To_` (как в `Filters/Rule/README.md` и `FilterExtensions`).
- `GroupedAutoCompleteResult<TKey, TValue>` и строка `GroupedItemDto<TKey, TValue>` остаются публичным контрактом grouped autocomplete; handler в библиотеке не обязателен.
- Пустой client sorting: сначала `[DefaultSort]`, иначе `Id` Asc, если свойство `Id` есть — стабильный `Skip`/`Take`.

---

## Закрыто (проверено в коде)

| # | Суть |
|---|---|
| ✅ Namespace split | `Dtos`/`Handlers` → `Pagination.*`, sort types → `Sorting.*` |
| ✅ Rule filter API | Добавлены `Filters.Rule` + `GetFiltered` / `GetIncludeFilter` + Rule README |
| ✅ #M1 `_REMOVE_Pagination` | Каталог удалён из product tree (leftover 2.0.0) |
| ✅ #L1 LICENSE badge | README badge ведёт на `LICENSE.md` (leftover 2.0.0) |
| ✅ #H7 CollectionName full path | dismissed: контракт — полный path `_To_`, код и Rule README совпадают |
| ✅ CHANGELOG 3.0.0 | Секция `## v3.0.0` через `update-changelog.mjs` |
| ✅ BREAKING 2.0.4→3.0.0 | TOC + секция namespace / rule filter |
| ✅ #H1 nuspec EF Core | `config.nuspec` `Microsoft.EntityFrameworkCore` **8.0.8** → **8.0.31**, как в csproj |
| ✅ #L1 grouped DTOs | dismissed: `GroupedAutoCompleteResult` нужен как публичный контракт; `GroupedItemDto` остаётся строкой этого результата |
| ✅ #L2 Id Asc fallback | dismissed: пустой sorting → `[DefaultSort]`, иначе `Id` Asc; так и должно быть для стабильной пагинации |
| ✅ #M1 IDataFilterService filter-only | Убраны paging/sort overloads; host после `GetFiltered` зовёт `PaginateAsync` |
| ✅ #M2 Rule docs | README / Rule README / Pagination README описывают filter-only сервис + общий Pagination |
| ✅ Rule filter extensions | `IDataFilterService` / `DataFilterService` сняты; `GetFiltered` / `GetIncludeFilter` — расширения `IQueryable` |
| ✅ Remove empty AddCrossDataFilter | Пустой DI-метод и упоминания в README / CONTRIBUTING сняты |
| ✅ Rename Rule filter types | `FilterExtensions`, `OperandFilterExtensions`, `FilterOperandDto` |
| ✅ #H2 resolve-target-version no stable tag | `grep` no-match больше не роняет скрипт; без `vX.Y.Z` → `from_version=0.0.0` |
| ✅ #H3 breaking-gate merge-base on shallow fetch | fetch без `--depth=1`; нет merge-base → fail, не silent pass |
| ✅ #H4 GetLambdaExpression dotted path | `Address.City` резолвится по сегментам; нет свойства → exception |
| ✅ #H5 remap no match | пустой remap lookup даёт `Where(_ => false)`, не все строки |
| ✅ #H6 remap EQUALS OR | несколько destination id склеиваются через `OrElse` |
| ✅ #H8 Sort string ToLower null-guard | null ключ остаётся null; non-null по-прежнему `ToLower` в общем `SortBy` |
| ✅ #H9 Nested sort path by segments | `Customer.Name` / `customer.name` резолвятся по сегментам; `AddOrder` получает полный CLR path |
| ✅ #H10 RequiredSort always appended | `[RequiredSort]` всегда идёт после client/`[DefaultSort]`; пустой sorting больше не глотает required key |
| ✅ #M3 GetLambdaExpression IsEmpty | `IsEmpty` не конвертирует value: `string` = null/`""`, reference/`Nullable<>` = null |
| ✅ #M4 Include filter on arrays | элемент `T[]` берётся через `GetElementType()`; `List<T>` / `ICollection<T>` без регрессии |
| ✅ #M6 SortBy unknown segment | неизвестный сегмент сразу бросает; нет silent sort по следующему найденному свойству |
| ✅ #M7 TO-DO open format | dismissed: bullet-пункты M1/M2/L1/L2 уже сняты при закрытии; open-секции пустые `---` |
| ✅ #M5 Pagination offset overflow | сдвиг `(page - 1) * pageSize` в `long`; offset > `int.MaxValue` даёт пустую страницу |

---

## Что в библиотеке уже нормально

- Pagination / autocomplete handlers остаются CQRS query entry-point’ами.
- Явный filter path описан в `Filters/Explicit/README.md`; Rule — в `Filters/Rule/README.md`.
- Pack по-прежнему `Cross.DataFilter/config.nuspec` + CI.

---

## Приоритет фиксов

_(пусто — релиз `3.0.0` опубликован; открытый backlog → [`TO-DO.md`](TO-DO.md).)_
