using AutoFixture;
using Azure.Data.Tables;

namespace WildGrowth.Tests.Builders;

public static class TableTransactionActionBuilder
{
    public static IEnumerable<TableTransactionAction> CreateTableTransactionsConcurrency(
        this Fixture fixture,
        IEnumerable<TableTransactionActionType> types)
        => types.Select(item => new TableTransactionAction(
            item,
            fixture
                .Build<TableEntity>()
                .With(x => x.PartitionKey, fixture.Create<string>())
                .With(x => x.RowKey, fixture.Create<string>())
                .Create()
        ));
}
