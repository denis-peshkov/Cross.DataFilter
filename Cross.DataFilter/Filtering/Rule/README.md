# Rule filter

`Filtering/Rule` is the **frontend-driven** filter engine. The grid (or form) sends operator + value per column; the host puts those into a filter DTO; `ApplyFiltering` reflects over the DTO and builds LINQ `Where`.

The host does **not** write per-field `Where`. Shared sorting (`SortingDto`) and paging (`page` from 1) still apply after the filter.

## When to use

| Prefer Rule | Prefer Explicit |
|---|---|
| UI (ag-Grid-style) sends operator + value per column | Handler needs custom LINQ, joins, or authorization scopes |
| Many similar columns; one generic query handler | Filter fields stay typed (`int?`, `DateTime?`) |
| Nested navigation (`nestedFilter`) or label→id remap | Protocol strings would hide domain rules |

## End-to-end flow

```text
Grid filter panel
  → JSON body / query string
  → PaginatedQuery<TFilter, TResult>  (page, pageSize, sorting, filter; Cross.DataFilter.CQRS)
  → handler: source.ApplyFiltering(...) then PaginateAsync(...)
  → PaginatedResult<TResult>  (data, count, page, pageSize)
```

Typical POST body the frontend sends (camelCase JSON):

```json
{
  "page": 1,
  "pageSize": 20,
  "sorting": [
    { "sortPropertyName": "name", "sortDirection": "Asc" }
  ],
  "filter": {
    "name": "Widget-|-contains",
    "sku": "SKU-10-|-startsWith",
    "price": "10_100-|-inRange",
    "createdAt": "2024-01-01-|-greaterThanOrEqual"
  }
}
```

Response shape:

```json
{
  "data": [ { "id": 1, "name": "Widget A" } ],
  "count": 42,
  "page": 1,
  "pageSize": 20
}
```

`count` is the **filtered** total, not the page length.

## DTOs

### Query envelope — `PaginatedQuery<TFilter, TResult>` (Cross.DataFilter.CQRS)

| Field | Type | Role |
|---|---|---|
| `page` | `int?` | 1-based page. Must be sent **together** with `pageSize`. |
| `pageSize` | `int?` | Page length. Validator: both in `1..int.MaxValue` when either is set. |
| `sorting` | `SortingDto[]?` | Multi-sort, applied after filter. |
| `filter` | `TFilter?` | Host DTO. Rule engine reads public properties via reflection. |

`TFilter` is **host-defined**. The library does not ship a universal filter class. Every filter property that should participate must be a **string** (or `ToString()` that yields the protocol). `int` / `DateTime` / `bool` properties stringify without `-|-` and are **silently skipped**.

```csharp
public sealed record GetProductsQuery : PaginatedQuery<ProductFilter, Product>
{
    public GetProductsQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, ProductFilter? filter)
        : base(page, pageSize, sorting, filter) { }
}

public sealed class ProductFilter
{
    public string? Name { get; set; }
    public string? Sku { get; set; }
    public string? Price { get; set; }
    public string? CreatedAt { get; set; }
}
```

`filter: null` is not guarded: `ApplyFiltering` calls `filter.GetType()` and throws. Send `{}` or an empty DTO instance.

### Sorting — `SortingDto`

| Field | Type | Role |
|---|---|---|
| `sortPropertyName` | `string` | Entity property. Matched **case-insensitively**. Also accepts `[JsonPropertyName]` names. Nested path uses `.` (`customer.name`). |
| `sortDirection` | `Asc` \| `Desc` \| omitted | Omitted → `Asc`. Enum numeric values: `Asc = 1`, `Desc = 2`. |

Unknown sort column → `ArgumentException`. `[NoSort]` on the property → `ArgumentException`. If the client sends no sorting, the engine uses `[DefaultSort]` attributes, otherwise `Id` ascending when `Id` exists. `[RequiredSort]` is always appended after the primary sort. `[SortBy]` sorts a column by other properties.

Filter **property** names are **case-sensitive** (`Type.GetProperty`). JSON camelCase (`name`) binds to `Name` on the DTO; the DTO property name must then match the **entity** property (`Name`), not the JSON key.

### Result — `PaginatedResult<T>`

| Field | Meaning |
|---|---|
| `data` | Current page |
| `count` | Rows after filter (before Skip/Take) |
| `page` / `pageSize` | Echo of the request |

### Column metadata — `FilterFieldDto` (response to the UI, not a row filter)

`AddFilterField` fills this list so the frontend can render operators and dropdowns. It does **not** filter rows.

| Field | Meaning |
|---|---|
| `name` | Column key. With `entityName`, becomes `Entity.Property`. |
| `type` | CLR type name; `Nullable<T>` unwraps to `T` (`Int32`, `String`, `DateTime`). |
| `values` | Allowed values for enums / lookups (empty = free text). |
| `translation` | Display label. **Not** set by `AddFilterField` — host fills it. |

```csharp
var fields = new List<FilterFieldDto>();
FilterFieldExtensions.AddFilterField(
    fields,
    propertyInfos: typeof(Product).GetProperties(),
    entityName: "",
    fieldValues:
    [
        ("Name", Array.Empty<string>()),
        ("Sku", new[] { "SKU-1", "SKU-2" }),
    ]);
foreach (var field in fields)
{
    field.Translation = localizer[field.Name];
}
```

### Structured condition — `FilterConditionDto`

Frontend-friendly object form of one cell. **`ApplyFiltering` does not read this type.** The host maps it either to a protocol string on `TFilter`, or to `GetLambdaExpression` tuples.

| Field | Meaning | Example |
|---|---|---|
| `name` | Entity property, or nested reference path with `.` | `Name`, `Address.City` |
| `operator` | Protocol token for `ApplyFiltering`; `OperatorEnum` name for `GetLambdaExpression`. Same operator words: `equal` / `Equal`, `contains` / `Contains`. | `contains` |
| `value` | Raw value, **without** `-|-` | `Widget` |
| `logicalOperator` | `And` / `Or` (only `GetLambdaExpression`) | `And` |

Map to the string protocol used by `ApplyFiltering`:

```csharp
static string ToRuleCell(FilterConditionDto condition)
    => $"{condition.Value}{FilterProtocol.FILTER_SEPARATOR}{condition.Operator}";
// "Widget-|-contains"
```

### Remap row — `RemapFieldDto`

Lookup table when the UI filters a **label** and the entity stores an **int id**.

| Field | Meaning |
|---|---|
| `mappedPath` | Must equal the **full** mapped path, including `_To_` |
| `sourceFieldValue` | Label shown in the UI (`Paid`) |
| `destinationFieldValue` | Stored int on the entity (`1`) |

## Wire format

Separator: `FilterProtocol.FILTER_SEPARATOR` = `-|-`.

```text
{value}-|-{rule}
```

| Part | Meaning | Example |
|---|---|---|
| `value` | Text before the **first** `-|-` | `Widget`, `10_100` |
| `rule` | Operator token | `contains`, `equal`, `inRange` |

A property is applied **only** if `ToString()` contains `-|-`. Bare `Widget` is ignored (not treated as `equal`).

### UI operator → `FilterOperators`

| Typical UI (`type`) | Token to put after `-|-` | Example cell |
|---|---|---|
| contains | `contains` | `Acme-|-contains` |
| notContains | `notContains` | `test-|-notContains` |
| equal | `equal` | `42-|-equal` |
| notEqual | `notEqual` | `0-|-notEqual` |
| startsWith | `startsWith` | `Wid-|-startsWith` |
| endsWith | `endsWith` | `Ltd-|-endsWith` |
| greaterThan | `greaterThan` | `18-|-greaterThan` |
| greaterThanOrEqual | `greaterThanOrEqual` | `2024-01-01-|-greaterThanOrEqual` |
| lessThan | `lessThan` | `100-|-lessThan` |
| lessThanOrEqual | `lessThanOrEqual` | `99.5-|-lessThanOrEqual` |
| inRange | `inRange` | `10_100-|-inRange` |

`inRange` value is `from_to` (underscore). Both ends are inclusive (`>=` and `<=`).

Several filled filter properties combine with **AND**. `ApplyFiltering` has **no OR** between columns. OR / mixed logic needs `ConditionFilterExtensions.GetLambdaExpression` or host `Where`.

### Value encoding by CLR type

Conversion is `TypeDescriptor` + `ConvertFromInvariantString`.

| Entity type | Send | Notes |
|---|---|---|
| `string` | as-is | `Contains` / `StartsWith` / `EndsWith` are ordinal and case-sensitive. |
| `int`, `long`, `decimal`, `double` | invariant | Decimal separator is `.`, not `,`. `99,5` fails. |
| `bool` | `true` / `false` | |
| `Guid` | `D` format | `3fa85f64-5717-4562-b3fc-2c963f66afa6` |
| `DateTime` | ISO-like | `2024-01-15` or `2024-01-15T00:00:00`. Avoid `_` inside `inRange` bounds. |
| `enum` | name or number | Converter accepts both if the type converter allows. |
| `int?` / other `Nullable<T>` | same as `T` | Flat `equal` converts to `Nullable<T>`. |
| non-string + `contains` | uses `ToString()` | `Price` `contains` `10` matches `110.00` after stringify — usually wrong; use comparison rules for numbers. |

## Handler

```csharp
public async Task<PaginatedResult<Product>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
{
    var source = _db.Products.AsNoTracking();
    var filtered = source.ApplyFiltering(query.Filter ?? new ProductFilter());

    return await filtered.PaginateAsync(
        query.Page,
        query.PageSize,
        query.Sorting,
        cancellationToken);
}
```

| Call | Returns | Use |
|---|---|---|
| `ApplyFiltering(filter)` | `IQueryable<T>` | Flat Rule filter on root entity properties |
| `ApplyFiltering(filter, nestedFilter: true)` | `IQueryable<T>` | Nested `_` paths |
| `ApplyFiltering(filter, nestedFilter: true, remapFields)` | `IQueryable<T>` | Nested paths and label→id remap |

Sort and page after the filter with shared `ApplySorting` / `PaginateAsync`. `nestedFilter` and `remapFields` are off by default. Nested UI columns require `nestedFilter: true`.

## Nested path filter

`nestedFilter: true` walks `_`-separated paths (`NESTED_PATH_SEPARATOR`).

```csharp
public sealed class OrderFilter
{
    [NestedPathMapping("Customer_Name")]
    public string? CustomerName { get; set; }

    [NestedPathMapping("Lines_Sku")]
    public string? LineSku { get; set; }
}

var filtered = source.ApplyFiltering(query.Filter ?? new OrderFilter(), nestedFilter: true);
```

| Path | Expression |
|---|---|
| `Customer_Name` | `order.Customer.Name …` |
| `Lines_Sku` | `order.Lines.Any(line => line.Sku …)` |
| `Customer_Address_City` | deeper reference chain |

Without `[NestedPathMapping]`, the **filter property name** is the path (`Customer_Name`, not `CustomerName`). Frontend JSON keys can stay camelCase (`customerName`); the attribute holds the entity path.

Two nested rules on the **same** collection are two separate `Any` calls (AND of “exists a line with …”):

```text
Lines_Sku      = SKU-1-|-equal
Lines_Quantity = 5-|-greaterThan
```

This matches orders that have a line with `SKU-1` **and** a (possibly different) line with quantity `> 5`. It does **not** mean the same line satisfies both. Same-line AND is not supported by the nested path engine.

`string` implements `IEnumerable`. A mistaken path `Name_Length` treats the string as a collection of `char`. Keep the last segment a real scalar property.

## Remap (label → id)

Path must contain `_To_`. `RemapFieldDto.MappedPath` equals that full path.

```csharp
[NestedPathMapping("Statuses_Name_To_StatusId")]
public string? StatusName { get; set; }

// UI: StatusName = "Pa-|-startsWith"
// lookup: Paid→1, Open→2, Void→3
// SQL-equivalent: StatusId == 1
```

```csharp
IReadOnlyCollection<RemapFieldDto> remapFields =
[
    new() { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Paid", DestinationFieldValue = 1 },
    new() { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Open", DestinationFieldValue = 2 },
    new() { MappedPath = "Statuses_Name_To_StatusId", SourceFieldValue = "Void", DestinationFieldValue = 3 },
];

var filtered = source.ApplyFiltering(filter, nestedFilter: true, remapFields);
```

Several matching labels become **OR** of `equal` on the id property. Remap runs only when `nestedFilter: true`.

## Corner cases and tricky queries

### Filter DTO shape

| Frontend / DTO input | Engine behavior |
|---|---|
| `filter` omitted / `null` | `NullReferenceException` in `ApplyFiltering`. Coalesce to `new TFilter()`. |
| `filter: {}` | No rules; sort + page only. |
| Property `null` or `""` | Skipped. |
| `"Widget"` (no `-|-`) | Skipped — **not** `equal`. |
| Extra JSON fields | Ignored by the serializer / unused DTO properties. |
| DTO property `Name` vs entity `Title` | Rule skipped (flat mode). Rename DTO property or use nested path + `[NestedPathMapping]`. |
| Typed DTO field `int Id` with JSON `42` | `ToString()` is `"42"`, no `-|-`, skipped. Rule filters need protocol strings. |

### Protocol parsing

| Cell | Behavior |
|---|---|
| `Acme-|-contains` | `Name.Contains("Acme")` |
| `Acme-|-Contains` | Token match is substring `Contains` on the **whole** cell; `FilterOperators` tokens are lowercase. `Contains` does **not** match `contains` → expression stays null → `Where` throws. Always send lowercase tokens. |
| `foo-|-` | Separator found, rule empty → null expression → throw. |
| `foo-|-unknown` | Unknown rule → throw. |
| `-|-contains` | Empty value; `string.Contains("")` is true for every non-null string. |
| `a-|-b-|-contains` | Value = `a`, remainder `b-|-contains` still contains `contains`. |
| Value contains an operator word | Match runs on the **full** cell. `contains-me-|-equal` hits `contains` first, so it becomes substring search, not `equal`. Keep values free of `contains`, `equal`, `greaterThan`, … |
| `10_100-|-inRange` | `>= 10 && <= 100` |
| `10-|-inRange` | `Split('_')` has one part → `IndexOutOfRangeException`. |
| `10_20_30-|-inRange` | Uses `[0]` and `[1]` only (`10` and `20`). |
| Dates in range | Prefer `2024-01-01_2024-01-31-|-inRange`. Underscores inside a bound break the split. |
| `greaterThanOrEqual` | Shorter token `greaterThan` is checked first and is a prefix → currently behaves as `>`. Same for `lessThanOrEqual` vs `lessThan`. |
| `notContains` | `notContains` contains the substring `contains` → currently behaves as `contains`. |
| Nested vs flat separator | Nested mode finds `-|-` ignore-case; flat mode is ordinal. Same cell can theoretically differ; send the literal `-|-`. |

### Types and nulls

| Case | Behavior |
|---|---|
| `equal` on `int` with `"abc"` | Converter throws. |
| `equal` on `string` | Ordinal equality, case-sensitive. |
| Nullable column `equal` `""` | Conversion / match depends on type; empty protocol value with a rule is still applied. |
| `contains` on `null` string column | EF/SQL vs in-memory differ; in-memory `NullReferenceException`. |
| Enum `equal` `Active` | Works if the enum converter accepts the name. |
| `notEqual` | `!=` after conversion. |

### Nested and remap

| Case | Behavior |
|---|---|
| `nestedFilter: false` with `[NestedPathMapping]` | Attribute ignored; engine looks up the **DTO property name** on the root entity. |
| Collection path | `Any(...)` — “at least one child”. Works for arrays and generic collections (`T[]`, `List<T>`, `ICollection<T>`). No `All`, no `Count`. |
| Two rules on one collection | Two `Any` — **not** the same child. |
| Null navigation (in-memory) | May throw; EF usually translates to SQL NULL checks. |
| Remap, no label matches | Id list empty → `Where(_ => false)` → **0 rows**. |
| Remap `MappedPath` typo | Empty lookup → same as no match → **0 rows**. |
| Remap + `greaterThan` | Lookup matching only implements string rules (`contains`…`endsWith`). Numeric tokens do not filter the lookup list as numbers. |
| Remap `notContains` | Same prefix bug as flat rules (`contains` wins). |

### Sorting + paging with filters

| Case | Behavior |
|---|---|
| `page: 2`, `pageSize: 20` | Skip 20, take 20 **after** filter and sort. |
| Only `page` or only `pageSize` | No Skip/Take (`ApplyPaging` requires both). Query validator rejects that pair. |
| `page: 0` | Validator rejects; raw `ApplyPaging` would `Skip` negative. |
| `(page - 1) * pageSize` > `int.MaxValue` | Empty page; offset is computed in `long`. |
| Sort `Name` vs filter `name` | Sort is ignore-case; filter reflection is case-sensitive on **CLR** names. |
| Filter reduces to 0 rows | `data: []`, `count: 0` — not an error. |

### Multi-condition on one column

The string protocol allows **one** cell per DTO property. “Name contains A **or** Name contains B” cannot be expressed as two `Name` properties.

Options:

1. Add two DTO fields mapped to the same entity property (nested path + `[NestedPathMapping("Name")]` twice) — still AND between properties.
2. Map `FilterConditionDto[]` to `GetLambdaExpression`. Remember: all `And` clauses are folded, all `Or` clauses are folded, then the two groups combine with **OR** — not left-to-right precedence.

```csharp
// (Name contains Widget AND Price >= 10) OR (Sku starts with OLD)
// GetLambdaExpression groups: AND-set OR OR-set
```

`GetLambdaExpression` takes `OperatorEnum` (`Equal`, `Contains`, `GreaterThan`, …). The string protocol takes `FilterOperators` tokens (`equal`, `contains`, …). The words match; only casing differs. Do not put an enum name into a `-|-` cell.

`GetLambdaExpression` walks dotted **reference** paths (`Address.City`). Collection paths (`Lines.Sku`) stay on `ApplyFiltering(..., nestedFilter: true)` with `_`. A missing segment throws; the filter is not skipped.

`GetLambdaExpression` `Contains` / `NotContains` call `string.Contains` on the member — the property must be `string`. The string-protocol helper can `ToString()` non-strings.

`GetLambdaExpression` `IsEmpty` ignores the comparison value. A `string` matches `null` or `""`. Other reference types and `Nullable<>` match `null`. Non-nullable value types never match.

## Direct helpers

One rule, no DTO:

```csharp
var q = db.Products.AsNoTracking();
q = FilterRuleHelper.RuleProcessing(q, "Name", "Widget", "Widget-|-contains");
```

`propertyValue` is the part before `-|-`; `condition` is the full cell.

Nested:

```csharp
q = FilterRuleHelper.RuleNestedPathProcessing(
    db.Orders.AsNoTracking(),
    ["Customer", "Name"],
    "Acme",
    "Acme-|-contains");
```

Int membership (`IN (...)`). Empty / null list = no extra filter:

```csharp
var inList = CollectionFilterExtensions.In<Product>(new List<int> { 1, 2, 5 }, "p", "Id");
var q = db.Products.Where(inList);
```

## Implementation notes (for host authors)

- Rules are chosen with `condition.Contains(token)` in a fixed order (`contains` → `notContains` → `equal` → … → `inRange`). Prefix / substring overlap is why `notContains` and `*OrEqual` currently collapse to the shorter token, and why values must not contain operator words.
- Unknown flat property: skip. Unknown nested leaf: `InvalidOperationException`.
- `ApplyFiltering` enumerates **public instance** properties of `TFilter` (`GetProperties()` default).

## See also

- Implementation: `Extensions/FilterExtensions.cs`, `Helpers/FilterRuleHelper.cs`, `Extensions/ConditionFilterExtensions.cs`, `Extensions/FilterFieldExtensions.cs`, `Extensions/CollectionFilterExtensions.cs`
