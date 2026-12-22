namespace Cross.DataFilter.CQRS.Tests.Common;

public class TestEntity
{
    public int Id { get; set; }

    [JsonPropertyName("entityName")]
    public string Name { get; set; }
}

public class TestEntityFilter
{
    public int Id { get; set; }
    public string Name { get; set; }
}
