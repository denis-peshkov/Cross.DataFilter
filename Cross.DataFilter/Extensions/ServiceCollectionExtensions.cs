namespace Cross.DataFilter.Extensions;

/// <summary>
/// DI registration for Cross.DataFilter (shared sorting/pagination + rule filter engine).
/// </summary>
public static class DataFilterServiceCollectionExtensions
{
    /// <summary>
    /// Registers Cross.DataFilter services (including rule-based <see cref="IDataFilterService"/>).
    /// </summary>
    public static IServiceCollection AddCrossDataFilter(this IServiceCollection services)
    {
        services.AddSingleton<IDataFilterService, DataFilterService>();
        return services;
    }
}
