using System.Collections;
using Azure.Data.Tables;

namespace WildGrowth.Core.TableSet.Models;

/// <summary>
///     Represents a collection of <see cref="TableTransactionAction"/>s.
/// </summary>
public sealed class TransactionActionCollection : IReadOnlyCollection<TableTransactionAction>
{
    /// <summary>
    ///     List of <see cref="TableTransactionAction"/>s.
    /// </summary>
    private readonly List<TableTransactionAction> _actions = [];

    /// <summary>
    ///     Gets the count of <see cref="TableTransactionAction"/> in the collection.
    /// </summary>
    public int Count => _actions.Count;

    /// <summary>
    ///     Checks if the collection contains any <see cref="TableTransactionAction"/>s.
    /// </summary>
    public bool Any => _actions.Count is not 0;

    /// <summary>
    ///     Lists the <see cref="TableTransactionAction"/>s in the collection.
    /// </summary>
    public IEnumerable<ITableEntity> Items
        => _actions.Select(x => x.Entity);

    /// <summary>
    ///     Gets the enumerator for the collection of <see cref="TableTransactionAction"/>s.
    /// </summary>
    /// <returns></returns>
    public IEnumerator<TableTransactionAction> GetEnumerator()
        => _actions.GetEnumerator();

    /// <summary>
    ///     Gets the enumerator for non-generic collections.
    /// </summary>
    /// <returns></returns>
    IEnumerator IEnumerable.GetEnumerator()
        => _actions.GetEnumerator();

    /// <summary>
    ///     Adds a <see cref="TableTransactionAction"/> to the collection.
    /// </summary>
    /// <param name="eventItem"></param>
    public void Add(TableTransactionAction eventItem)
        => _actions.Add(eventItem);

    /// <summary>
    ///     Adds a range of <see cref="TableTransactionAction"/>s to the collection.
    /// </summary>
    /// <param name="transactionActions"></param>
    public void AddRange(IEnumerable<TableTransactionAction> transactionActions)
        => _actions.AddRange(transactionActions);
}
