using Azure.Data.Tables;
using WildGrowth.Infrastructure.Models.Types;

namespace WildGrowth.Infrastructure.Models;

/// <summary>
///     Table query filter builder for <see cref="TableClient"/>.
/// </summary>
public class TableFilter
{
    /// <summary>
    ///     Filter builder.
    /// </summary>
    private List<string> FilterBuilder { get; } = [];

    /// <summary>
    ///     Filter.
    /// </summary>
    public string Filter => string.Join(" ", FilterBuilder);
    
    #region Core

    /// <summary>
    ///     Creates a new filter.
    /// </summary>
    /// <returns></returns>
    public static TableFilter CreateFilter()
        => new();

    /// <summary>
    ///     Adds an AND filter.
    /// </summary>
    /// <returns></returns>
    public TableFilter And()
        => RegisterFilter(AndFilter());

    /// <summary>
    ///     And filter.
    /// </summary>
    /// <returns></returns>
    public static string AndFilter()
        => "and";

    /// <summary>
    ///     Adds an OR filter.
    /// </summary>
    /// <returns></returns>
    public TableFilter Or()
        => RegisterFilter(OrFilter());

    /// <summary>
    ///     Or filter.
    /// </summary>
    /// <returns></returns>
    public static string OrFilter()
        => "or";

    /// <summary>
    ///     Adds a condition.
    /// </summary>
    /// <param name="condition"></param>
    /// <returns></returns>
    public static string WithCondition(string condition)
        => "(" + condition + ")";

    #endregion

    #region Where

    /// <summary>
    ///     Adds a WHERE clause to the filter.
    /// </summary>
    /// <param name="propertyName"></param>
    /// <param name="value"></param>
    /// <param name="propertyType"></param>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    public TableFilter Where(
        string propertyName,
        string value,
        Type? propertyType = null,
        QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal)
        => RegisterFilter(WhereQuery(propertyName, value, propertyType, comparisonType));

    /// <summary>
    ///     WHERE filter.
    /// </summary>
    /// <param name="propertyName"></param>
    /// <param name="value"></param>
    /// <param name="propertyType"></param>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    public static string WhereQuery(
        string propertyName,
        string value,
        Type? propertyType = null,
        QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal)
        => propertyType switch
        {
            not null when propertyType == typeof(Guid)
                => $"{propertyName} {GetComparisonOperator(comparisonType ?? QueryFilterComparisonsType.Equal)} guid'{value}'",
            _
                => $"{propertyName} {GetComparisonOperator(comparisonType ?? QueryFilterComparisonsType.Equal)} '{value}'"
        };

    #endregion

    #region Any

    /// <summary>
    ///     Adds an ANY clause to the filter.
    /// </summary>
    /// <param name="values"></param>
    /// <param name="filter"></param>
    /// <returns></returns>
    public TableFilter Any(
        IEnumerable<string> values,
        Func<string, string> filter)
        => RegisterFilter(AnyQuery(values, filter));

    /// <summary>
    ///     ANY filter.
    /// </summary>
    /// <param name="values"></param>
    /// <param name="filter"></param>
    /// <returns></returns>
    public static string AnyQuery(
        IEnumerable<string> values,
        Func<string, string> filter)
        => WithCondition(
            string.Join(
                $" {OrFilter()} ",
                values.Select(filter)
            )
        );

    #endregion

    #region StartWith

    /// <summary>
    ///     Adds a STARTS WITH clause to the filter.
    /// </summary>
    /// <param name="propertyName"></param>
    /// <param name="startsWith"></param>
    /// <param name="propertyType"></param>
    /// <returns></returns>
    public TableFilter StartWith(
        string propertyName,
        string startsWith,
        Type? propertyType = null)
        => RegisterFilter(StartWithQuery(propertyName, startsWith, propertyType));

    /// <summary>
    ///     STARTS WITH filter.
    /// </summary>
    /// <param name="propertyName"></param>
    /// <param name="startsWith"></param>
    /// <param name="propertyType"></param>
    /// <returns></returns>
    public static string StartWithQuery(
        string propertyName,
        string startsWith,
        Type? propertyType = null)
        => WithCondition(
            string.Join(
                $" {AndFilter()} ",
                [
                    WhereQuery(propertyName, startsWith, propertyType, QueryFilterComparisonsType.GreaterThanOrEqual),
                    WhereQuery(propertyName, GetEndsWithValue(startsWith), propertyType, QueryFilterComparisonsType.LessThan)
                ]
            )
        );

    #endregion

    #region Tools

    /// <summary>
    ///     Registers a filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    private TableFilter RegisterFilter(string filter)
    {
        FilterBuilder.Add(filter);
        return this;
    }

    /// <summary>
    ///     Gets the value for the ends with filter.
    /// </summary>
    /// <param name="startsWith"></param>
    /// <returns></returns>
    private static string GetEndsWithValue(string startsWith)
        => startsWith[..^1] + startsWith[^1] + 1;

    /// <summary>
    ///     Gets the comparison operator.
    /// </summary>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    private static string GetComparisonOperator(QueryFilterComparisonsType comparisonType)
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

    #endregion
}
