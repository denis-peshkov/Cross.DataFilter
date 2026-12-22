namespace Cross.DataFilter.Pagination.Dtos;

public interface IHasPaging
{
    int? Page { get; }

    int? PageSize { get; }
}
