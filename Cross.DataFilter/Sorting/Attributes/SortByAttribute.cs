namespace Cross.DataFilter.Sorting.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class SortByAttribute : Attribute
{
    public string[] PropertyNames { get; }

    public SortByAttribute(params string[] propertyNames)
    {
        PropertyNames = propertyNames;
    }
}
