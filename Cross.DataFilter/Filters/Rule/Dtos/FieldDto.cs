namespace Cross.DataFilter.Filters.Rule.Dtos;

public class FieldDto
{
    public string Name { get; set; }

    public string Type { get; set; }

    public IReadOnlyCollection<string> Values { get; set; }

    public string Translation { get; set; }
}
