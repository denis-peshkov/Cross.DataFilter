namespace Cross.DataFilter.Filters.Rule.Services;

public interface IDataFilterService
{
    /// <summary>
    /// Возвращает сущность с фильтром, сортировкой, пагинацией.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности.</typeparam>
    /// <typeparam name="TFilter">Тип модели поиска.</typeparam>
    /// <param name="entities">Коллекция сущностей.</param>
    /// <param name="filter">Модель фильтра.</param>
    /// <param name="sorting">Коллекция моделей сортировки (multi-sort).</param>
    /// <param name="page">Страница с 1; null вместе с pageSize — без пагинации.</param>
    /// <param name="pageSize">Размер страницы; null вместе с page — без пагинации.</param>
    /// <param name="includeFilter">Вложенный фильтр.</param>
    /// <returns>Объект, представляющий сущность или количество записей в запросе в виде json-сериализованного объекта.</returns>
    (int Count, IQueryable<TEntity> Data) GetFiltered<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter, IReadOnlyCollection<SortingDto>? sorting, int? page, int? pageSize, bool includeFilter = false)
        where TEntity : class;

    /// <summary>
    /// Возвращает коллецию фильтрованных сущностей и количество их без пагинации.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности.</typeparam>
    /// <typeparam name="TFilter">Тип модели поиска.</typeparam>
    /// <param name="entities">Коллекция сущностей.</param>
    /// <param name="filter">Модель фильтра.</param>
    /// <param name="sorting">Коллекция моделей сортировки (multi-sort).</param>
    /// <param name="includeFilter">Вложенный фильтр.</param>
    /// <param name="remapFields">Коллекция перемапливаемых полей.</param>
    /// <returns>Объект, представляющий коллецию фильтрованных сущностей и количество их.</returns>
    IQueryable<TEntity> GetFiltered<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter, IReadOnlyCollection<SortingDto>? sorting, bool includeFilter = false, IReadOnlyCollection<RemapFieldDto>? remapFields = null)
        where TEntity : class;

    /// <summary>
    /// Возвращает коллецию фильтрованных сущностей и количество их.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности.</typeparam>
    /// <typeparam name="TFilter">Тип модели поиска.</typeparam>
    /// <param name="entities">Коллекция сущностей.</param>
    /// <param name="filter">Модель фильтра.</param>
    /// <param name="sorting">Коллекция моделей сортировки (multi-sort).</param>
    /// <param name="page">Страница с 1; null вместе с pageSize — без пагинации.</param>
    /// <param name="pageSize">Размер страницы; null вместе с page — без пагинации.</param>
    /// <param name="includeFilter">Вложенный фильтр.</param>
    /// <param name="remapFields">Коллекция перемапливаемых полей.</param>
    /// <returns>Объект, представляющий коллецию фильтрованных сущностей и количество их.</returns>
    (IQueryable<TEntity> Data, int Count) GetFilteredPaginated<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter, IReadOnlyCollection<SortingDto>? sorting, int? page, int? pageSize, bool includeFilter = false, IReadOnlyCollection<RemapFieldDto>? remapFields = null)
        where TEntity : class;

    /// <summary>
    /// Возвращает фильтрованную коллекцию. Применяется, если в сущностях есть вложенные сущности.
    /// Вложенные сущности должны быть помечены в фильтре знаком "_".
    /// Пример: Users_Name, где Users - это вложенная сущность основной сущности (корневой), где происходит фильтрация, а Name - это конечное название свойства для фильтрации, которое находится в сущности Users.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности.</typeparam>
    /// <typeparam name="TFilter">Тип фильтра.</typeparam>
    /// <param name="entities">Коллекция сущностей.</param>
    /// <param name="filter">Фильтр.</param>
    /// <param name="remapFields">Коллекция перемапливаемых полей.</param>
    /// <returns>Фильтрованная коллекция.</returns>
    IQueryable<TEntity> GetIncludeFilter<TEntity, TFilter>(IQueryable<TEntity> entities, TFilter filter, IReadOnlyCollection<RemapFieldDto>? remapFields = null);

    /// <summary>
    /// Пагинация (page с 1) через общий <c>ApplyPaging</c>; null page/pageSize — без пагинации.
    /// </summary>
    (IQueryable<TEntity> Data, int Count) GetPaginated<TEntity>(IQueryable<TEntity> entities, int? page, int? pageSize)
        where TEntity : class;
}
