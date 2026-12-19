namespace Cross.DataFilter.Sorting.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class DefaultSortAttribute : Attribute
{
    public SortDirectionEnum Direction { get; }

    public int Order { get; }

    public DefaultSortAttribute(SortDirectionEnum direction = SortDirectionEnum.Asc)
        : this(0, direction)
    {
    }

    public DefaultSortAttribute(int order, SortDirectionEnum direction = SortDirectionEnum.Asc)
    {
        Direction = direction;
        Order = order;
    }
}
