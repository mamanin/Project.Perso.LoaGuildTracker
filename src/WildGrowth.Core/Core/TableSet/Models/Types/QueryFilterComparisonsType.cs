using WildGrowth.Core.TableSet.Query;

namespace WildGrowth.Core.TableSet.Models.Types;

/// <summary>
///     Represents the type of comparison to be used in a query filter.
/// </summary>
public enum QueryFilterComparisonsType
{
    /// <summary>
    ///     The comparison is equal.
    /// </summary>
    Equal,

    /// <summary>
    ///     The comparison is greater than.
    /// </summary>
    GreaterThan,

    /// <summary>
    ///     The comparison is greater than or equal.
    /// </summary>
    GreaterThanOrEqual,

    /// <summary>
    ///     The comparison is less than.
    /// </summary>
    LessThan,

    /// <summary>
    ///     The comparison is less than or equal.
    /// </summary>
    LessThanOrEqual,

    /// <summary>
    ///     The comparison is not equal.
    /// </summary>
    NotEqual
}

/// <summary>
///     Extensions for <see cref="QueryFilterComparisonsType"/> to convert it to its string representation used in <see cref="TableQuery{TEntity}"/>
/// </summary>
public static class QueryFilterComparisonsTypeExtensions
{
    /// <summary>
    ///     Converts the <see cref="QueryFilterComparisonsType"/> to its string representation used in <see cref="TableQuery{TEntity}"/>
    /// </summary>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    public static string GetComparator(this QueryFilterComparisonsType? comparisonType)
        => comparisonType switch
        {
            QueryFilterComparisonsType.Equal => "eq",
            QueryFilterComparisonsType.GreaterThan => "gt",
            QueryFilterComparisonsType.GreaterThanOrEqual => "ge",
            QueryFilterComparisonsType.LessThan => "lt",
            QueryFilterComparisonsType.LessThanOrEqual => "le",
            QueryFilterComparisonsType.NotEqual => "ne",
            _ => throw new ArgumentOutOfRangeException(nameof(comparisonType), comparisonType, null)
        };
}
