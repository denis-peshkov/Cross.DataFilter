namespace Cross.DataFilter.Pagination.Dtos;

public class NamedDto
{
    public int Id { get; set; }

    [DefaultSort]
    public string Name { get; set; }
}
