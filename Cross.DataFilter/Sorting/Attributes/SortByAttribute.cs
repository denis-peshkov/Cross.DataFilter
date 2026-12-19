namespace Cross.DataFilter.Sorting.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class SortByAttribute : Attribute
{
    public string[] Paths { get; }

    public SortByAttribute(params string[] paths)
    {
        Paths = paths;
    }
}
