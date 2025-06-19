using Azure.Data.Tables;
using WildGrowth.Core.TableSet.Abstractions;
using WildGrowth.Core.TableSet.Query;

namespace WildGrowth.Core.TableSet.Extensions;

/// <summary>
///     Extension methods for <see cref="ITableSet{T}"/>.
/// </summary>
public static class TableSetQueryExtensions
{
    /// <summary>
    ///     Creates a queryable interface for the table set that supports fluent query building.
    /// </summary>
    /// <typeparam name="TEntity">The type of entity in the table set.</typeparam>
    /// <param name="tableSet">The table set to make queryable.</param>
    /// <returns>A <see cref="TableQuery{TEntity}"/> instance for building queries.</returns>
    /// <exception cref="ArgumentNullException">Thrown when tableSet is null.</exception>
    public static TableQuery<TEntity> AsQueryable<TEntity>(this ITableSet<TEntity> tableSet)
        where TEntity : class, ITableEntity
    {
        ArgumentNullException.ThrowIfNull(tableSet);

        return new TableQuery<TEntity>(tableSet);
    }
}
