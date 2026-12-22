namespace Cross.DataFilter.Pagination.Dtos;

public class GroupedItemDto<TKey, TValue>
{
    public string GroupName { get; set; }

    public bool Status { get; set; }

    public TKey Key { get; set; }

    public TValue Value { get; set; }
}
