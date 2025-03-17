using Azure.Data.Tables;

namespace WildGrowth.Extensions;

/// <summary>
///     Extension methods for <see cref="TableTransactionAction"/>.
/// </summary>
public static class TransactionActionsExtensions
{
    /// <summary>
    ///     Distinct the <see cref="TableTransactionAction"/>s by primary key.
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static IEnumerable<IGrouping<string, TableTransactionAction>> DistinctTransactionActionByPrimaryKey(this IEnumerable<TableTransactionAction> source)
    {
        var actionsByPartitionKeyGroups = source
            .GroupBy(x => x.Entity.PartitionKey)
            .ToList();
        
        foreach (var actionsByPartitionKeyGroup in actionsByPartitionKeyGroups)
        {
            var actionsByRowKeyGroups = actionsByPartitionKeyGroup
                .GroupBy(x => x.Entity.RowKey)
                .ToList();
            
            if (actionsByRowKeyGroups.All(x => x.Count() is 1))
                yield return actionsByPartitionKeyGroup;

            var mergedActions = actionsByRowKeyGroups
                .Select(x => x.MergeTransactionActionsByRowKey())
                .OfType<TableTransactionAction>()
                .GroupBy(x => x.Entity.PartitionKey);

            foreach (var grouped in mergedActions)
                yield return grouped;
        }
    }

    /// <summary>
    ///     Merges the <see cref="TableTransactionAction"/>s by row key.
    /// </summary>
    /// <param name="group"></param>
    /// <returns></returns>
    private static TableTransactionAction? MergeTransactionActionsByRowKey(this IGrouping<string, TableTransactionAction> group)
    {
        TableTransactionAction? mergedAction = null;
        
        foreach (var action in group)
            mergedAction = mergedAction?.MergeTransactionAction(action) ?? action;
        
        return mergedAction;
    }

    /// <summary>
    ///     Merges the <see cref="TableTransactionAction"/>s.
    /// </summary>
    /// <param name="previous"></param>
    /// <param name="current"></param>
    /// <returns></returns>
    private static TableTransactionAction? MergeTransactionAction(this TableTransactionAction previous, TableTransactionAction current)
    {
        if (previous.ActionType.Equals(current.ActionType))
            return new TableTransactionAction(current.ActionType, current.Entity);
        
        return (previous.ActionType, current.ActionType) switch
        {
            // Add action && Delete action merge
            (TableTransactionActionType.Add or TableTransactionActionType.Delete, TableTransactionActionType.Delete or TableTransactionActionType.Add)
                => null,
            // Add action merge
            (TableTransactionActionType.Add, TableTransactionActionType.UpdateMerge or TableTransactionActionType.UpdateReplace)
                => new TableTransactionAction(TableTransactionActionType.Add, current.Entity),
            (TableTransactionActionType.UpdateMerge or TableTransactionActionType.UpdateReplace, TableTransactionActionType.Add)
                => new TableTransactionAction(TableTransactionActionType.Add, previous.Entity),
            // Delete action merge
            (TableTransactionActionType.Delete, TableTransactionActionType.UpdateMerge or TableTransactionActionType.UpdateReplace)
                => new TableTransactionAction(TableTransactionActionType.Delete, previous.Entity),
            (TableTransactionActionType.UpdateMerge or TableTransactionActionType.UpdateReplace, TableTransactionActionType.Delete)
                => new TableTransactionAction(TableTransactionActionType.Delete, current.Entity),
            // Update action merge
            (TableTransactionActionType.UpdateMerge or TableTransactionActionType.UpdateReplace, TableTransactionActionType.UpdateReplace or TableTransactionActionType.UpdateMerge)
                => new TableTransactionAction(TableTransactionActionType.UpdateReplace, current.Entity),
            (TableTransactionActionType.UpdateMerge, TableTransactionActionType.UpsertMerge or TableTransactionActionType.UpsertReplace)
                => new TableTransactionAction(TableTransactionActionType.UpsertReplace, current.Entity),
            (TableTransactionActionType.UpdateReplace, TableTransactionActionType.UpsertMerge or TableTransactionActionType.UpsertReplace)
                => new TableTransactionAction(TableTransactionActionType.UpsertReplace, current.Entity),
            // Other actions are not supported on merge
            _ => new TableTransactionAction(TableTransactionActionType.UpsertReplace, current.Entity)
        };
    }
}
