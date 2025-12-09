using System.Collections;
using WildGrowth.Core.TableSet.Models.Types;
using WildGrowth.Core.TableSet.Query;

namespace WildGrowth.Core.TableSet.Models;

/// <summary>
///     Collection of filters for <see cref="TableQuery{TEntity}"/>
/// </summary>
public sealed class FilterCollection : IReadOnlyCollection<string>
{
    /// <summary>
    ///     List of filters.
    /// </summary>
    private readonly List<string> _filters = [];

    /// <summary>
    ///     Gets number of filters in the collection.
    /// </summary>
    public int Count => _filters.Count;

    /// <summary>
    ///     Gets the enumerator for the collection of filters.
    /// </summary>
    /// <returns></returns>
    public IEnumerator<string> GetEnumerator()
        => _filters.GetEnumerator();

    /// <summary>
    ///     Gets the enumerator for non-generic collections.
    /// </summary>
    /// <returns></returns>
    IEnumerator IEnumerable.GetEnumerator()
        => _filters.GetEnumerator();

    /// <summary>
    ///     Adds a filter to the collection with an optional <see cref="QueryClauseType"/>.
    /// </summary>
    /// <param name="filter"></param>
    /// <param name="clauseType"></param>
    public void RegisterFilter(string filter, QueryClauseType? clauseType = null)
    {
        if (_filters.Count is not 0 && clauseType.HasValue)
            _filters.Add(clauseType.GetOperator());

        _filters.Add(filter);
    }
}

/// <summary>
///     Extensions for <see cref="FilterCollection"/> to facilitate building filter expressions.
/// </summary>
public static class FilterCollectionExtensions
{
    /// <param name="filters"></param>
    extension(FilterCollection filters)
    {
        /// <summary>
        ///     Converts the <see cref="FilterCollection"/> to a string representation.
        /// </summary>
        /// <returns></returns>
        public string ToQuery()
            => string.Join(" ", filters);

        /// <summary>
        ///     Where clause for a filter expression with an optional <see cref="QueryClauseType"/>.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="type"></param>
        /// <param name="comparisonType"></param>
        /// <param name="clauseType"></param>
        public FilterCollection Where(
            string name,
            string value,
            Type? type = null,
            QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal,
            QueryClauseType? clauseType = null)
        {
            if (filters.Count is not 0 && clauseType is null)
                clauseType = QueryClauseType.And;

            filters.RegisterFilter(CreateFilter(name, value, type, comparisonType), clauseType);
            return filters;
        }
    }

    /// <summary>
    ///     Creates a filter expression for a value.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="value"></param>
    /// <param name="type"></param>
    /// <param name="comparisonType"></param>
    /// <returns></returns>
    private static string CreateFilter(string name, string value, Type? type, QueryFilterComparisonsType? comparisonType)
        => $"{name} {comparisonType.GetComparator()} {FormatValue(value, type)}";

    #region Utility Methods

    /// <summary>
    ///     Formats the value based on its type for use in a filter expression.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    /// <remarks>
    ///     Default type formatting will wrap the value in single quotes.
    /// </remarks>
    private static string FormatValue(string value, Type? type)
        => type switch
        {
            not null when type == typeof(Guid) => $"guid'{value}'",
            not null when type == typeof(DateTime) => $"datetime'{value}'",
            not null when type == typeof(DateTimeOffset) => $"datetime'{value}'",
            not null when type == typeof(bool) => value.ToLowerInvariant(),
            not null when IsNumericType(type) => value,
            _ => $"'{value}'"
        };

    /// <summary>
    ///     Checks if the type is a numeric type.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    /// <remarks>
    ///     Only supports double, long, and int types as numeric types as per
    ///     <see href="https://learn.microsoft.com/en-us/rest/api/storageservices/understanding-the-table-service-data-model#property-types">Azure Table Storage </see>.
    /// </remarks>
    private static bool IsNumericType(Type type)
        => type == typeof(double) || type == typeof(long) || type == typeof(int);

    #endregion
}
