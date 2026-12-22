namespace Cross.DataFilter.Sorting.Dtos;

public class SortingDto
{
    /// <summary>
    /// CLR property name, <c>[JsonPropertyName]</c> alias, or nested path such as <c>Customer.Name</c>.
    /// </summary>
    public string SortPropertyName { get; init; }

    /// <summary>
    /// Sort direction. Omitted values are treated as <see cref="SortDirectionEnum.Asc"/>.
    /// </summary>
    public SortDirectionEnum? SortDirection { get; init; }
}
