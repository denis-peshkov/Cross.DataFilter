namespace Cross.DataFilter.Filtering.Rule.Attributes;

public class NestedPathMappingAttribute : Attribute
{
    public string NestedPath { get; }

    public NestedPathMappingAttribute(string nestedPath)
    {
        NestedPath = nestedPath;
    }
}
