using WildGrowth.Infrastructure.Models;

namespace WildGrowth.Repositories.Tables.Abstractions;

/// <summary>
///     Base class for table repositories.
/// </summary>
public class BaseTableRepository
{
    /// <summary>
    ///     Creates a query filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    protected static string CreateQueryFilter(Func<TableFilter, TableFilter> filter)
        => filter(TableFilter.CreateFilter()).Filter;
}
