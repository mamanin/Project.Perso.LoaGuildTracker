using Azure.Data.Tables;

namespace WildGrowth.Core.TableSet.Extensions;

/// <summary>
///     Extension methods for <see cref="TableTransactionAction" />.
/// </summary>
public static class TransactionActionsExtensions
{
    /// <summary>
    ///     Error message for unsupported merge actions.
    /// </summary>
    private static readonly string MergeActionNotSupportedError =
        $"{TableTransactionActionType.UpdateMerge} and {TableTransactionActionType.UpsertMerge} are unsupported on transaction.";

    /// <summary>
    ///     Distinct the <see cref="TableTransactionAction" />s by primary key.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static IEnumerable<IGrouping<string, TableTransactionAction>> DistinctTransactionActionsByPrimaryKey(this IEnumerable<TableTransactionAction> source)
    {
        var actionsByPartitionKeyGroups = source
            .GroupBy(x => x.Entity.PartitionKey)
            .ToList();

        foreach (var actionsByPartitionKeyGroup in actionsByPartitionKeyGroups)
        {
            var actions = actionsByPartitionKeyGroup
                .GroupBy(x => x.Entity.RowKey)
                .Select(MergeTransactionActionsByRowKey)
                .OfType<TableTransactionAction>()
                .ToList();

            if (actions.Count == 0)
                continue;

            yield return actions
                .GroupBy(_ => actionsByPartitionKeyGroup.Key)
                .First();
        }
    }

    /// <summary>
    ///     Merges the <see cref="TableTransactionAction" />s by row key.
    /// </summary>
    /// <param name="group"></param>
    /// <returns></returns>
    private static TableTransactionAction? MergeTransactionActionsByRowKey(IGrouping<string, TableTransactionAction> group)
        => group.Aggregate<TableTransactionAction, TableTransactionAction?>(null, MergeTransactionActions);

    /// <summary>
    ///     Merges the <see cref="TableTransactionAction" />s.
    /// </summary>
    /// <param name="previous"></param>
    /// <param name="current"></param>
    /// <exception cref="NotSupportedException"></exception>
    /// <returns></returns>
    /// <remarks>
    ///     <para>
    ///         <see cref="TableTransactionActionType.Delete" /> will throw exception if the entity does not exist.
    ///     </para>
    ///     <para>
    ///         <see cref="TableTransactionActionType.UpdateMerge" /> is not supported.
    ///     </para>
    ///     <para>
    ///         <see cref="TableTransactionActionType.UpsertMerge" /> is not supported.
    ///     </para>
    /// </remarks>
    private static TableTransactionAction? MergeTransactionActions(TableTransactionAction? previous, TableTransactionAction current)
        => previous?.ActionType switch
        {
            null
                => current,
            _ when previous.ActionType.Equals(current.ActionType)
                => current,
            TableTransactionActionType.Add
                => current.ActionType switch
                {
                    TableTransactionActionType.Delete
                        => null,
                    TableTransactionActionType.UpdateReplace or TableTransactionActionType.UpsertReplace
                        => new TableTransactionAction(TableTransactionActionType.Add, current.Entity),
                    _ => throw new NotSupportedException(MergeActionNotSupportedError)
                },
            TableTransactionActionType.UpdateReplace or TableTransactionActionType.UpsertReplace
                => current.ActionType switch
                {
                    TableTransactionActionType.Add or TableTransactionActionType.UpdateReplace or TableTransactionActionType.UpsertReplace
                        => new TableTransactionAction(TableTransactionActionType.UpsertReplace, current.Entity),
                    TableTransactionActionType.Delete
                        => new TableTransactionAction(TableTransactionActionType.Delete, previous.Entity),
                    _ => throw new NotSupportedException(MergeActionNotSupportedError)
                },
            TableTransactionActionType.Delete
                => current.ActionType switch
                {
                    TableTransactionActionType.Add or TableTransactionActionType.UpdateReplace or TableTransactionActionType.UpsertReplace
                        => new TableTransactionAction(TableTransactionActionType.UpdateReplace, current.Entity),
                    _ => throw new NotSupportedException(MergeActionNotSupportedError)
                },
            _ => throw new NotSupportedException(MergeActionNotSupportedError)
        };
}
