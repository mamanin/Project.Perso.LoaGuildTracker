using AutoFixture;
using Azure.Data.Tables;

namespace WildGrowth.Tests.Builders;

public static class TableTransactionActionBuilder
{
    public static IEnumerable<TableTransactionAction> CreateTableTransactionsConcurrency(
        this Fixture fixture,
        IEnumerable<TableTransactionActionType> types)
    {
        var partitionKey = fixture.Create<string>();
        var rowKey = fixture.Create<string>();
        
        return types.Select(item => new TableTransactionAction(
            item,
            fixture
                .Build<TableEntity>()
                .With(x => x.PartitionKey, partitionKey)
                .With(x => x.RowKey, rowKey)
                .Create()
        ));
    }
}
