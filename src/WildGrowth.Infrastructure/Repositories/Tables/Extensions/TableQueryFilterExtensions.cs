using Azure.Data.Tables;
using WildGrowth.Repositories.Tables.Types;

namespace WildGrowth.Repositories.Tables.Extensions;

/// <summary>
///     Extensions for <see cref="TableClient"/>.
/// </summary>
public static class TableQueryFilterExtensions
{
    #region Core

    /// <summary>
    ///     Default filter for the table.
    /// </summary>
    public static string TableQueryFilter => string.Empty;

    /// <summary>
    ///     Adds an 'and' to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    public static string And(this string filter)
        => filter + " and ";

    /// <summary>
    ///     Adds an 'or' to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <returns></returns>
    public static string Or(this string filter)
        => filter + " or ";

    /// <summary>
    ///     Adds a conditions to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="conditionFilters"></param>
    /// <returns></returns>
    public static string In(this string filter, IEnumerable<string> conditionFilters)
        => filter
            .WithCondition(
                string.Join(
                    string.Empty.Or(),
                    conditionFilters.Select(f => string.Empty.WithCondition(f))
                )
            );

    /// <summary>
    ///     Adds a condition pattern to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="condition"></param>
    /// <returns></returns>
    public static string WithCondition(this string filter, string condition)
        => filter + " (" + condition + ") ";

    #endregion

    #region With

    /// <summary>
    ///     Adds a primary key check to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <returns></returns>
    public static string WithPrimaryKey(this string filter, string partitionKey, string rowKey)
        => filter
            .WithPartitionKey(partitionKey)
            .And()
            .WithRowKey(rowKey);

    /// <summary>
    ///     Adds a partition key check to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="partitionKey"></param>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    public static string WithPartitionKey(this string filter, string partitionKey, QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal)
        => filter.WithProperty(nameof(ITableEntity.PartitionKey), partitionKey, comparisonType);

    /// <summary>
    ///     Adds a row key check to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="rowKey"></param>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    public static string WithRowKey(this string filter, string rowKey, QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal)
        => filter.WithProperty(nameof(ITableEntity.RowKey), rowKey, comparisonType);

    /// <summary>
    ///     Adds a property check to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="propertyName"></param>
    /// <param name="value"></param>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    public static string WithProperty(this string filter, string propertyName, string value, QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal)
        => WithProperty(filter, propertyName, typeof(string), value, comparisonType);

    /// <summary>
    ///     Adds a property check to the filter.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="propertyName"></param>
    /// <param name="propertyType"></param>
    /// <param name="value"></param>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    public static string WithProperty(
        this string? filter,
        string propertyName,
        Type propertyType,
        string value,
        QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal)
        => propertyType switch
        {
            not null when propertyType == typeof(Guid) => filter +
                                                          $" {propertyName} {GetComparisonOperator(comparisonType ?? QueryFilterComparisonsType.Equal)} guid'{value}' ",
            _ => filter + $" {propertyName} {GetComparisonOperator(comparisonType ?? QueryFilterComparisonsType.Equal)} '{value}' "
        };

    #endregion

    #region WithStartsWith

    /// <summary>
    ///     Adds a starts with filter for the partition key.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="startsWith"></param>
    /// <returns></returns>
    public static string WithPartitionKeyStartsWith(this string filter, string startsWith)
        => filter.WithPropertyStartsWith(nameof(ITableEntity.PartitionKey), typeof(string), startsWith);

    /// <summary>
    ///     Adds a starts with filter for the row key.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="startsWith"></param>
    /// <returns></returns>
    public static string WithRowKeyStartsWith(this string filter, string startsWith)
        => filter.WithPropertyStartsWith(nameof(ITableEntity.RowKey), typeof(string), startsWith);

    /// <summary>
    ///     Adds a starts with filter for a property.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="propertyName"></param>
    /// <param name="startsWith"></param>
    /// <returns></returns>
    public static string WithPropertyStartsWith(this string filter, string propertyName, string startsWith)
        => filter.WithPropertyStartsWith(propertyName, typeof(string), startsWith);

    /// <summary>
    ///     Adds a starts with filter for a property.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="propertyName"></param>
    /// <param name="propertyType"></param>
    /// <param name="startsWith"></param>
    /// <returns></returns>
    public static string WithPropertyStartsWith(this string filter, string propertyName, Type propertyType, string startsWith)
        => filter
            .WithCondition(
                string.Join(
                    string.Empty.And(),
                    [
                        string.Empty.WithProperty(propertyName, propertyType, startsWith, QueryFilterComparisonsType.GreaterThanOrEqual),
                        string.Empty.WithProperty(propertyName, propertyType, GetEndsWithValue(startsWith), QueryFilterComparisonsType.LessThan)
                    ]
                )
            );

    #endregion

    #region Tools

    /// <summary>
    ///     Define the end of a string use for a starts with filter.
    /// </summary>
    /// <param name="startsWith"></param>
    /// <returns></returns>
    private static string GetEndsWithValue(string startsWith)
        => startsWith[..^1] + startsWith[^1] + 1;

    /// <summary>
    ///     Get the comparison operator for the filter.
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
