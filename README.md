[![License](https://img.shields.io/github/license/denis-peshkov/Cross.DataFilter?cacheSeconds=3600)](LICENSE.md)
[![GitHub Release Date](https://img.shields.io/github/release-date/denis-peshkov/Cross.DataFilter?label=released)](https://github.com/denis-peshkov/Cross.DataFilter/releases)
[![NuGetVersion](https://img.shields.io/nuget/v/Cross.DataFilter.svg)](https://nuget.org/packages/Cross.DataFilter/)
[![NugetDownloads](https://img.shields.io/nuget/dt/Cross.DataFilter.svg)](https://nuget.org/packages/Cross.DataFilter/)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=Cross.DataFilter&metric=coverage)](https://sonarcloud.io/summary/new_code?id=Cross.DataFilter)
[![issues](https://img.shields.io/github/issues/denis-peshkov/Cross.DataFilter)](https://github.com/denis-peshkov/Cross.DataFilter/issues)
[![.NET PR](https://github.com/denis-peshkov/Cross.DataFilter/actions/workflows/dotnet.yml/badge.svg?event=pull_request)](https://github.com/denis-peshkov/Cross.DataFilter/actions/workflows/dotnet.yml)

![Size](https://img.shields.io/github/repo-size/denis-peshkov/Cross.DataFilter)
[![GitHub contributors](https://img.shields.io/github/contributors/denis-peshkov/Cross.DataFilter)](https://github.com/denis-peshkov/Cross.DataFilter/contributors)
[![GitHub commits since latest release (by date)](https://img.shields.io/github/commits-since/denis-peshkov/Cross.DataFilter/latest?label=new+commits)](https://github.com/denis-peshkov/Cross.DataFilter/commits/master)
![Activity](https://img.shields.io/github/commit-activity/w/denis-peshkov/Cross.DataFilter)
![Activity](https://img.shields.io/github/commit-activity/m/denis-peshkov/Cross.DataFilter)
![Activity](https://img.shields.io/github/commit-activity/y/denis-peshkov/Cross.DataFilter)

![TFM](https://img.shields.io/badge/TFM-net6.0%20%7C%20net7.0%20%7C%20net8.0%20%7C%20net9.0%20%7C%20net10.0%20%7C%20net11.0-512BD4)

# Cross.DataFilter

A lightweight .NET library designed to simplify data filtering, sorting, and pagination in Entity Framework Core applications. The library provides a robust set of tools for handling common data access patterns with a focus on performance and extensibility.

Cross.CQRS query bases, validators, and the autocomplete handler ship in [`Cross.DataFilter.CQRS`](Cross.DataFilter.CQRS/README.md).

Main Features:

- **Advanced Pagination**
    - Efficient query pagination with skip/take operations
    - Support for both IQueryable and IEnumerable collections
    - Built-in page size and count tracking

- **Dynamic Sorting**
    - Attribute-based sorting configuration
    - Multi-level property sorting
    - Case-insensitive string comparison
    - Support for complex object sorting

- **AutoComplete Support**
    - Autocomplete result contracts and grouped DTOs
    - Built-in pagination for large datasets
    - Query bases and the default handler live in Cross.DataFilter.CQRS

- **Flexible Architecture**
    - Query extensions on IQueryable
    - Cross.CQRS / MediatR hosts use Cross.DataFilter.CQRS
    - Support for custom filtering logic

The library is particularly useful for building modern web applications that require efficient data handling with minimal boilerplate code.

## Install with nuget.org:

https://www.nuget.org/packages/Cross.DataFilter

https://www.nuget.org/packages/Cross.DataFilter.CQRS

## Installation

Clone repository or Install Nuget Package
```
Install-Package Cross.DataFilter
Install-Package Cross.DataFilter.CQRS
```

## Filtering models

Shared **sorting** (`SortingDto`, `ApplySorting`) and **pagination** (`PaginateAsync`, `IHasPaging`) live outside the filter engines. Cross.CQRS query envelopes (`PaginatedQuery`) live in Cross.DataFilter.CQRS.

| Model | Location | Who applies filter |
|---|---|---|
| **Explicit** | [`Filtering/Explicit`](Cross.DataFilter/Filtering/Explicit/README.md) | Host handler (`Where` on `query.Filter`) |
| **Rule** | [`Filtering/Rule`](Cross.DataFilter/Filtering/Rule/README.md) | Library (`value-|-rule` string protocol) |

## Quick Start

### Explicit filter + pagination query

```csharp
public sealed record MyPaginatedQuery : PaginatedQuery<MyFilter, MyEntity>
{
    public MyPaginatedQuery(int? page, int? pageSize, IReadOnlyCollection<SortingDto>? sorting, MyFilter? filter)
        : base(page, pageSize, sorting, filter) { }
}
```

`PaginatedQuery` is in Cross.DataFilter.CQRS. HTTP hosts bind `SortingDto[]` (or `IReadOnlyCollection<SortingDto>`) and pass that collection into the query. Reports that also return totals inherit `PaginatedQueryWithTotals<TFilter, TResult, TTotals>`. In the handler, apply `query.Filter` with explicit LINQ, then call `PaginateAsync` (see [`Filtering/Explicit/README.md`](Cross.DataFilter/Filtering/Explicit/README.md)).

### AutoComplete Implementation

```csharp
public sealed record MyAutoCompleteQuery : AutoCompleteQuery<MyFilter>
{
    public MyAutoCompleteQuery(int? page, int? pageSize, MyFilter filter)
        : base(page, pageSize, filter) { }
}
```

Paging and `IHasPaging`: [`Pagination/README.md`](Cross.DataFilter/Pagination/README.md). Query bases and the autocomplete handler: [`Cross.DataFilter.CQRS/README.md`](Cross.DataFilter.CQRS/README.md).

### Rule filter (optional)

```csharp
IReadOnlyCollection<SortingDto>? sorting =
[
    new() { SortPropertyName = "Name", SortDirection = SortDirectionEnum.Asc },
    new() { SortPropertyName = "Id", SortDirection = SortDirectionEnum.Asc },
];
var filtered = db.Entities.ApplyFiltering(filter);
// paging: page starts at 1; null page/pageSize = no paging
var page = await filtered.PaginateAsync(page: 1, pageSize: 20, sorting, cancellationToken);
```

Call `ApplyFiltering` on the query. Details and examples: [`Filtering/Rule/README.md`](Cross.DataFilter/Filtering/Rule/README.md).

## Issues and Pull Request

Contribution is welcomed. If you would like to provide a PR please add some testing.

## How To's

Please use [Wiki](https://github.com/denis-peshkov/Cross.DataFilter/wiki) for documentation and usage examples.

### Complete usage examples can be found in the test project ###
Note - test project is not a part of nuget package. You have to clone repository.

## Roadmap:

### Memory Optimization
- [ ] Large dataset optimization
  - [ ] Общая оптимизация для больших наборов данных:
    - [ ] Эффективные стратегии подсчета общего количества записей
    - [x] Асинхронная загрузка данных
- [ ] Streaming results for large datasets
  - [ ] Специфический подход обработки данных:
    - [ ] Потоковая передача данных без загрузки всего набора в память
    - [ ] Использование yield return для постепенной обработки
    - [ ] Чтение данных частями (batch processing)
- [ ] Memory-efficient data structures
  - [ ] Фокус на **выборе структур данных**:
    - [ ] Использование ArrayPool<T> вместо обычных массивов
    - [ ] Применение Span<T>/Memory<T> для работу с памятью без аллокаций
    - [ ] Структуры вместо классов где это уместно
    - [ ] Использование компактных коллекций (например, BitArray вместо bool[])

### AutoComplete
- [x] Performance improvements

### Filtering
- [x] Dynamic filters
  - [x] Важная и базовая функциональность:
    - [x] Создание фильтров "на лету"
    - [x] Изменение условий фильтрации без перезагрузки
    - [x] **Это основа современной системы фильтрации**
- [ ] Composite conditions
  - [ ] Необходимо для сложной фильтрации:
    - [x] Комбинирование условий через AND/OR
    - [ ] Группировка условий в скобках
    - [ ] Пример: (Status = 'Active' AND Price > 100) OR (IsSpecial = true)
    - [ ] **Нужно если простых фильтров недостаточно**
- [ ] Custom comparison operators
  - [ ] Может быть избыточным:
    - [ ] Стандартных операторов (=, >, <, !=, LIKE) часто достаточно
    - [ ] Имеет смысл только при специфичных требованиях
    - [ ] Пример: геопространственные операторы, специальные текстовые сравнения
    - [ ] **Можно отложить или убрать, если нет особых требований**
- [x] Nested property filters
  - [x] Зависит от структуры данных:
    - [x] Нужно если у вас сложные объекты с вложенностью
    - [x] Пример: User.Address.City или Order.Items[].Product.Category
    - [x] **Необходимо только при работе со сложными объектами**

### Sorting
- [x] Multi-level sorting
  - [x] **Важная базовая функциональность:**
    - [x] Сортировка по нескольким полям одновременно
    - [x] Пример: сначала по статусу, потом по дате, потом по имени
    - [x] Разные направления сортировки для разных полей
    - [x] **Это стандартное требование для современных таблиц**
- [x] Nested property sorting
  - [x] Зависит от структуры данных:
    - [x] Нужно при работе со сложными объектами
    - [x] Пример: сортировка по User.Profile.LastName
    - [x] Полезно при связанных данных
    - [x] **Необходимо только при наличии вложенных объектов**
- [ ] Custom comparators
  - [ ] Может быть избыточным:
    - [ ] Стандартных компараторов часто достаточно
    - [ ] Нужно для специальных случаев:
      - [ ] Сложная логика сравнения
      - [ ] Специфичные бизнес-правила
      - [ ] Кастомный порядок сортировки
    - [ ] **Можно отложить до появления особых требований**
- [x] Sort expression building
  - [x] Зависит от реализации:
    - [x] Построение динамических выражений сортировки
    - [x] Преобразование UI-команд в выражения для БД
    - [x] Интеграция с ORM или другими системами
    - [x] **Техническая необходимость зависит от архитектуры**

### Database Integration
- [x] EF Core optimization
- [ ] MongoDB support
