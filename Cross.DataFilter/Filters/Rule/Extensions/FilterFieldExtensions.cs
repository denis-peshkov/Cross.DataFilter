namespace Cross.DataFilter.Filters.Rule.Extensions;

public static class FilterFieldExtensions
{
    private const string PROPERTY_TYPE_NAME = "Nullable`1";

    public static ICollection<FilterFieldDto> AddFilterField(List<FilterFieldDto> advancedFilterFields, IEnumerable<PropertyInfo> propertyInfos, string entityName, IReadOnlyCollection<(string FieldName, IReadOnlyCollection<string> Values)> fieldValues)
    {
        advancedFilterFields ??= new List<FilterFieldDto>();

        var fields = fieldValues.Select(x => x.FieldName).ToArray();

        var result = propertyInfos
            .Where(x=> fields.Contains(x.Name))
            .Select(propertyInfo => new FilterFieldDto
            {
                Name = string.IsNullOrEmpty(entityName) ? propertyInfo.Name : entityName + "." + propertyInfo.Name,
                Type = propertyInfo.PropertyType.Name == PROPERTY_TYPE_NAME ? Nullable.GetUnderlyingType(propertyInfo.PropertyType)?.Name : propertyInfo.PropertyType.Name,
                Values = fieldValues.FirstOrDefault(x => x.FieldName == propertyInfo.Name).Values
            })
            .ToList();

        advancedFilterFields.AddRange(result);

        // Возвращение результата.
        return advancedFilterFields;
    }
}
