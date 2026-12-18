Ниже — **проблемы внутри библиотеки**, по уровню критичности. Аудит по дельте ветки относительно базовой ветки (обычно `master`).

> **Версия:** `3.0.0` · **ветка:** `dev` · **база:** `origin/master` (`v2.0.4`) · **дата:** `2026-12-18`
>
> **Релиз (если есть):** https://github.com/denis-peshkov/Cross.DataFilter/releases/tag/v3.0.0
>
> **Легенда:** ⬜ open · ✅ done · 🟨 partial / принято · ❌ blocker
>
> **Предыдущий план:** [`docs/RELEASE-PLAN-2.0.0.md`](RELEASE-PLAN-2.0.0.md)
>
> Дельта: `origin/master...HEAD` — **11** коммитов · **93** файла · **+2397 / −732**. Open: C0 H8 M5 L0.

**CodeRabbit:**
- `2026-12-18` · log `.cursor/skills/coderabbit/.cache/cr-dev-vs-origin-master-all-20261218-231034.jsonl` · 15 findings (C 0 Critical, M 10 Major, m 5 Minor) → Open: C0 H8 M5 L0.

**PR:** —

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

### H2. `resolve-target-version.sh` падает без stable tag

⬜ `latest_published` гоняет `grep` в pipeline при `set -euo pipefail`. Если нет `vX.Y.Z`, `grep` даёт exit 1 и скрипт не доходит до fallback `from_version=0.0.0`.

### H3. Breaking-gate не видит `docs/BREAKING.md` на depth-1 fetch

⬜ `check-breaking-gate.sh` делает `git fetch --depth=1` и затем `git diff BASE...HEAD`. Без merge-base трёхточечный diff может не увидеть изменение BREAKING (особенно fork PR). Title `BREAKING:` при этом всё ещё срабатывает.

### H4. Advanced filter не ходит по dotted field

⬜ `OperandFilterExtensions.BuildExpression` берёт `typeof(TEntity).GetProperty(propertyName)`. Имя вида `Address.City` даёт `null`, выражение `null`. `AddAdvancedFilterField` при непустом `entityName` как раз отдаёт `Entity.Property`. `FilterExtensions` dotted path отдельно ведёт в `RuleIncludeProcessing` (`_`).

### H5. Remap без совпадений не фильтрует

⬜ `RuleRemapProcessing`: если `BuildRemapExpression` не нашёл destination values, `expression` остаётся `null` и исходный query возвращается без `Where` — фильтр молча пропускается.

### H6. Remap EQUALS не склеивает несколько destination через OR

⬜ В `FilterRuleHelper.BuildExpression` ветка `EQUALS` всегда делает `expression = Expression.Equal(...)` и игнорирует накопленный предикат. При нескольких remap-совпадениях остаётся последнее равенство, а не OR. `Filters/Rule/README.md` обещает OR.

### H8. Sort по string вызывает `ToLower()` без null-guard

⬜ `OrderingExtension.SortBy` для `string` строит `Expression.Call(exp, ToLower)`. Для nullable string ключа runtime/EF падает на `null`.

### H9. Nested sort name не резолвится по сегментам

⬜ `GetProperty` для `Customer.Name` на каждом шаге сравнивает property с **полной** строкой `sortPropertyName`, а не с текущим сегментом. README обещает nested path через `.` (`customer.name`).

### H10. `[RequiredSort]` применяется только если колонка уже в client sorting

⬜ После основного sort `requredSorts` фильтрует `sorting.Select(SortColumnName).Contains(x.Name.ToLowerInvariant())`. Пустой sorting или другой ключ не добавляет required sort; `Id` не матчится с `id` из‑за регистра client name.

---

## Средний (противоречия / баги контрактов)

### M3. `OperatorEnum.IsEmpty` нет в `ExpressionHelper.Operators`

⬜ `BuildExpression` для не-Contains операторов индексирует словарь. `IsEmpty` объявлен в enum, в словаре его нет → `KeyNotFoundException`.

### M4. Nested collection filter ломается на массивах

⬜ `RuleIncludeProcessing`: `isCollection` true для массива, затем `GetGenericArguments()[0]` — у `T[]` generic arguments пустые.

### M5. Pagination offset считается в `int`

⬜ `ApplyPaging` и `AutoCompleteQueryHandler` делают `(page - 1) * pageSize` в `int`. Большие page/pageSize дают overflow вместо пустой страницы.

### M6. Sort path продолжает обход после неизвестного сегмента

⬜ `SortBy` при `GetProperty == null` не бросает сразу и идёт к следующему сегменту на том же `exp`. Ошибка всплывает позже и хуже диагностируется.

### M7. `docs/TO-DO.md` open items не в формате `### Id. Title`

⬜ Канон skill: open C/H/M/L как `### M13. Title` + описание без `⬜`. Сейчас пункты M1/M2/L1/L2 — markdown bullets `- \`M1\` — …`.

---

## Низкий (техдолг / несогласованности)

---

## Принято (осознанный trade-off)

- SemVer только через `GitVersion.yml` (`next-version: 3.0.0`).
- Maintainer kit (`.cursor` rules/skills/triage, CONTRIBUTING) — часть репозитория, не NuGet.
- CHANGELOG целевой версии — dated `## vX.Y.Z` до git tag / GitHub Release (не `Unreleased`).
- TFM библиотеки: `net8.0`.
- Публичные namespace split (`Pagination` / `Sorting` / `Filters.Rule`) — осознанный breaking этой дельты; миграция в `docs/BREAKING.md`.
- Remap `CollectionName` равен **полному** mapped path включая `_To_` (как в `Filters/Rule/README.md` и `FilterExtensions`).
- `GroupedAutoCompleteResult<TKey, TValue>` и строка `GroupedItemDto<TKey, TValue>` остаются публичным контрактом grouped autocomplete; handler в библиотеке не обязателен.
- Пустой client sorting: сначала `[Sort]`, иначе `Id` Asc, если свойство `Id` есть — стабильный `Skip`/`Take`.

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
| ✅ #L2 Id Asc fallback | dismissed: пустой sorting → `[Sort]`, иначе `Id` Asc; так и должно быть для стабильной пагинации |
| ✅ #M1 IDataFilterService filter-only | Убраны paging/sort overloads; host после `GetFiltered` зовёт `PaginateAsync` |
| ✅ #M2 Rule docs | README / Rule README / Pagination README описывают filter-only сервис + общий Pagination |
| ✅ Rule filter extensions | `IDataFilterService` / `DataFilterService` сняты; `GetFiltered` / `GetIncludeFilter` — расширения `IQueryable` |
| ✅ Remove empty AddCrossDataFilter | Пустой DI-метод и упоминания в README / CONTRIBUTING сняты |
| ✅ Rename Rule filter types | `FilterExtensions`, `OperandFilterExtensions`, `FilterOperandDto` |

---

## Что в библиотеке уже нормально

- Pagination / autocomplete handlers остаются CQRS query entry-point’ами.
- Явный filter path описан в `Filters/Explicit/README.md`; Rule — в `Filters/Rule/README.md`.
- Pack по-прежнему `Cross.DataFilter/config.nuspec` + CI.

---

## Приоритет фиксов

1. **H5 / H6** — remap: пустой match и OR для EQUALS.
2. **H4 / M3** — advanced filter: dotted path и `IsEmpty`.
3. **H8 / H9 / H10 / M6** — sorting: null `ToLower`, nested names, RequiredSort, path errors.
4. **M4 / M5** — include на массивах; overflow offset.
5. **H3** — breaking-gate merge-base на shallow fetch.
6. **H2 / M7** — tooling: `from_version=0.0.0`; формат TO-DO.

Открытый backlog вне дельты → [`TO-DO.md`](TO-DO.md).
