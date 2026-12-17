namespace Cross.DataFilter.Filters.Rule.Attributes;

public class IncludedMappingAttribute : Attribute
{
    public string IncludedEntityProperty { get; }

    public IncludedMappingAttribute(string includedEntityProperty)
    {
        IncludedEntityProperty = includedEntityProperty;
    }
}
