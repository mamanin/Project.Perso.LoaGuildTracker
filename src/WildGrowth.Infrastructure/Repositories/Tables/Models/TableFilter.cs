using WildGrowth.Repositories.Tables.Types;

namespace WildGrowth.Repositories.Tables.Models;

public class TableFilter
{
    public string Filter => FilterBuilder.Count != 0
        ? string.Join(" ", FilterBuilder)
        : string.Empty;

    private List<string> FilterBuilder { get; } = [];

    #region Core
    
    public static TableFilter CreateFilter()
        => new();

    public TableFilter And()
        => RegisterFilter(AndFilter());

    public static string AndFilter()
        => "and";
    
    public TableFilter Or()
        => RegisterFilter(OrFilter());
    
    public static string OrFilter()
        => "or";
    
    public static string WithCondition(string condition)
        => "(" + condition + ")";

    #endregion

    #region Where
    
    public TableFilter Where(
        string propertyName,
        string value,
        Type? propertyType = null,
        QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal)
        => RegisterFilter(WhereQuery(propertyName, value, propertyType, comparisonType));
    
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

    
    public TableFilter Any(
        IEnumerable<string> values,
        Func<string, string> filter)
        => RegisterFilter(AnyQuery(values, filter));
    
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

    public TableFilter StartWith(
        string propertyName,
        string startsWith,
        Type? propertyType = null)
        => RegisterFilter(StartWithQuery(propertyName, startsWith, propertyType));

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
    
    private TableFilter RegisterFilter(string filter)
    {
        FilterBuilder.Add(filter);
        return this;
    }
    
    private static string GetEndsWithValue(string startsWith)
        => startsWith[..^1] + startsWith[^1] + 1;
    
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
