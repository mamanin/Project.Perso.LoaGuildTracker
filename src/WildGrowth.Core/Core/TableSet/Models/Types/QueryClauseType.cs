using WildGrowth.Core.TableSet.Query;

namespace WildGrowth.Core.TableSet.Models.Types;

/// <summary>
///     Represents the logical operator to be used when combining query filters.
/// </summary>
public enum QueryClauseType
{
    /// <summary>
    ///     AND operator.
    /// </summary>
    And,

    /// <summary>
    ///     OR operator.
    /// </summary>
    Or
}

/// <summary>
///     Extensions for <see cref="QueryClauseType"/> to convert it to its string representation used in <see cref="TableQuery{TEntity}"/>
/// </summary>
public static class QueryClauseTypeExtensions
{
    /// <summary>
    ///     Converts the <see cref="QueryClauseType"/> to its string representation used in <see cref="TableQuery{TEntity}"/>.
    /// </summary>
    /// <param name="clauseType"></param>
    /// <returns></returns>
    public static string GetOperator(this QueryClauseType? clauseType)
        => clauseType switch
        {
            QueryClauseType.And => "and",
            QueryClauseType.Or => "or",
            _ => throw new ArgumentOutOfRangeException(nameof(clauseType), clauseType, null)
        };
}
