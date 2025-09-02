using Azure.Data.Tables;
using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Models;
using WildGrowth.Core.TableSet.Models.Types;

namespace WildGrowth.Core.TableSet.Query;

/// <summary>
///     Fluent query builder for Azure Table Storage entities.
/// </summary>
/// <typeparam name="TEntity"></typeparam>
public class TableQuery<TEntity> : IAsyncEnumerable<TEntity>
    where TEntity : class, ITableEntity
{
    private readonly ITableSet<TEntity> _tableSet;
    private readonly FilterCollection _filters = [];

    /// <summary>
    ///     Returns the query string built from the <see cref="_filters"/>.
    /// </summary>
    private string _query => _filters.ToQuery();

    public TableQuery(ITableSet<TEntity> tableSet)
    {
        _tableSet = tableSet ?? throw new ArgumentNullException(nameof(tableSet));
    }

    /// <summary>
    ///     Gets an asynchronous enumerator for the query results.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public IAsyncEnumerator<TEntity> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        => _tableSet
            .QueryAsync(
                string.IsNullOrWhiteSpace(_query)
                    ? throw new ArgumentException(nameof(_query))
                    : _query,
                cancellationToken)
            .GetAsyncEnumerator(cancellationToken);

    /// <summary>
    ///     Adds a filter to the query with an optional <see cref="QueryClauseType"/>.
    /// </summary>
    /// <param name="name">
    ///     It is mandatory to filter on the <see cref="TableEntity.PartitionKey"/> or on the <see cref="TableEntity.RowKey"/> for faster requests.
    /// </param>
    /// <param name="value"></param>
    /// <param name="type"></param>
    /// <param name="comparisonType"></param>
    /// <param name="clauseType"></param>
    /// <returns></returns>
    public TableQuery<TEntity> Where(
        string name,
        string value,
        Type? type = null,
        QueryFilterComparisonsType? comparisonType = QueryFilterComparisonsType.Equal,
        QueryClauseType? clauseType = null)
    {
        if (_filters.Count is not 0 && clauseType is null)
            clauseType = QueryClauseType.And;

        _filters.Where(name, value, type, comparisonType, clauseType);
        return this;
    }

    /// <summary>
    ///     Adds a filter to the query using a <see cref="FilterBuilderDelegate"/> for more complex filtering logic.
    /// </summary>
    /// <param name="values"></param>
    /// <param name="filterBuilder"></param>
    /// <param name="clauseType"></param>
    /// <returns></returns>
    public TableQuery<TEntity> WhereAny(
        IEnumerable<string> values,
        FilterBuilderDelegate filterBuilder,
        QueryClauseType? clauseType = null)
    {
        if (_filters.Count is not 0 && clauseType is null)
            clauseType = QueryClauseType.And;

        List<string> anyFilters = [];

        anyFilters.AddRange(
            values
                .Select(value => filterBuilder(new FilterCollection(), value))
                .Select(filter => filter.ToQuery())
        );

        _filters.RegisterFilter($"({string.Join(" or ", anyFilters)})", clauseType);
        return this;
    }
}
