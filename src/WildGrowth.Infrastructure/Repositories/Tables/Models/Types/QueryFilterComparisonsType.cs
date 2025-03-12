namespace WildGrowth.Repositories.Tables.Models.Types;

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
