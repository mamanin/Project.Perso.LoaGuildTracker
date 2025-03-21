using AutoFixture;
using AutoFixture.Xunit2;
using Azure.Data.Tables;
using FluentAssertions;
using WildGrowth.Extensions;
using WildGrowth.Tests.Builders;

namespace WildGrowth.Tests.Extensions;

public class TransactionActionsExtensionsTests
{
    private readonly Fixture _fixture = new();
    
    private readonly string MergeActionNotSupportedError =
        $"{TableTransactionActionType.UpdateMerge} and {TableTransactionActionType.UpsertMerge} are unsupported on transaction.";

    [Fact]
    public void GivenTableTransactionActionsWithoutConcurrency_WhenDistinctTransactionActionsByPrimaryKey_ReturnsTableTransactionActions()
    {
        // Arrange
        IList<TableTransactionAction> transactions = [
            new(TableTransactionActionType.Add, _fixture.Create<TableEntity>()),
            new(TableTransactionActionType.Delete, _fixture.Create<TableEntity>()),
            new(TableTransactionActionType.UpsertReplace, _fixture.Create<TableEntity>()),
            new(TableTransactionActionType.UpsertMerge, _fixture.Create<TableEntity>()),
            new(TableTransactionActionType.UpdateReplace, _fixture.Create<TableEntity>()),
            new(TableTransactionActionType.UpdateMerge, _fixture.Create<TableEntity>())
        ];

        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey()
            .ToList();
        
        // Assert
        result.Count
            .Should()
            .Be(transactions.Count);
        
        result
            .Select((x, index) => x.All(y => y.Entity == transactions[index].Entity))
            .All(isEqual => isEqual)
            .Should()
            .BeTrue();
    }

    #region Add
    
    [Fact]
    public void GivenAddAndAddItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsAddCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Add,  TableTransactionActionType.Add]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .Should()
            .Be(transactions[1]);
    }
    
    [Fact]
    public void GivenAddAndUpdateReplaceItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpdateReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Add,  TableTransactionActionType.UpdateReplace]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.Add);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenAddAndUpdateMergeItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ThrowsNotSupportedException()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Add, TableTransactionActionType.UpdateMerge]
        ).ToList();
        
        // Act
        var exception = Assert.Throws<NotSupportedException>(() => transactions
            .DistinctTransactionActionsByPrimaryKey().ToList());
        
        // Assert
        exception
            .Message
            .Should()
            .Be(MergeActionNotSupportedError);
    }
    
    [Fact]
    public void GivenAddAndUpsertReplaceItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpsertReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Add,  TableTransactionActionType.UpsertReplace]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.Add);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenAddAndUpsertMergeItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ThrowsNotSupportedException()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Add, TableTransactionActionType.UpsertMerge]
        ).ToList();
        
        // Act
        var exception = Assert.Throws<NotSupportedException>(() => transactions
            .DistinctTransactionActionsByPrimaryKey().ToList());
        
        // Assert
        exception
            .Message
            .Should()
            .Be(MergeActionNotSupportedError);
    }
    
    [Fact]
    public void GivenAddAndDeleteTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsNull()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Add,  TableTransactionActionType.Delete]
        );

        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();
        
        transaction
            .Should()
            .BeNull();
    }

    #endregion

    #region Delete
    
    [Fact]
    public void GivenDeleteAndAddItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpdateReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Delete,  TableTransactionActionType.Add]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.UpdateReplace);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenDeleteAndUpdateReplaceItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpdateReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Delete,  TableTransactionActionType.UpdateReplace]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.UpdateReplace);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenDeleteAndUpdateMergeItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ThrowsNotSupportedException()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Delete, TableTransactionActionType.UpdateMerge]
        ).ToList();
        
        // Act
        var exception = Assert.Throws<NotSupportedException>(() => transactions
            .DistinctTransactionActionsByPrimaryKey().ToList());
        
        // Assert
        exception
            .Message
            .Should()
            .Be(MergeActionNotSupportedError);
    }
    
    [Fact]
    public void GivenDeleteAndUpsertReplaceItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpdateReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Delete,  TableTransactionActionType.UpsertReplace]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.UpdateReplace);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenDeleteAndUpsertMergeItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ThrowsNotSupportedException()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Delete, TableTransactionActionType.UpsertMerge]
        ).ToList();
        
        // Act
        var exception = Assert.Throws<NotSupportedException>(() => transactions
            .DistinctTransactionActionsByPrimaryKey().ToList());
        
        // Assert
        exception
            .Message
            .Should()
            .Be(MergeActionNotSupportedError);
    }
    
    [Fact]
    public void GivenDeleteAndDeleteItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsDeleteCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.Delete,  TableTransactionActionType.Delete]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .Should()
            .Be(transactions[1]);
    }

    #endregion

    #region UpdateReplace
    
    [Fact]
    public void GivenUpdateReplaceAndAddItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpsertReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpdateReplace,  TableTransactionActionType.Add]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.UpsertReplace);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenUpdateReplaceAndUpdateReplaceItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpdateReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpdateReplace,  TableTransactionActionType.UpdateReplace]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .Should()
            .Be(transactions[1]);
    }
    
    [Fact]
    public void GivenUpdateReplaceAndUpdateMergeItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ThrowsNotSupportedException()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpdateReplace, TableTransactionActionType.UpdateMerge]
        ).ToList();
        
        // Act
        var exception = Assert.Throws<NotSupportedException>(() => transactions
            .DistinctTransactionActionsByPrimaryKey().ToList());
        
        // Assert
        exception
            .Message
            .Should()
            .Be(MergeActionNotSupportedError);
    }
    
    [Fact]
    public void GivenUpdateReplaceAndUpsertReplaceItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpsertReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpdateReplace,  TableTransactionActionType.UpsertReplace]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.UpsertReplace);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenUpdateReplaceAndUpsertMergeItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ThrowsNotSupportedException()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpdateReplace, TableTransactionActionType.UpsertMerge]
        ).ToList();
        
        // Act
        var exception = Assert.Throws<NotSupportedException>(() => transactions
            .DistinctTransactionActionsByPrimaryKey().ToList());
        
        // Assert
        exception
            .Message
            .Should()
            .Be(MergeActionNotSupportedError);
    }
    
    [Fact]
    public void GivenUpdateReplaceAndDeleteItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsDeletePrevious()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpdateReplace,  TableTransactionActionType.Delete]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.Delete);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[0].Entity);
    }
    
    #endregion

    #region UpsertReplace
    
    [Fact]
    public void GivenUpsertReplaceAndAddItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpsertReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpdateReplace,  TableTransactionActionType.Add]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.UpsertReplace);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenUpsertReplaceAndUpdateReplaceItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpdateReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpsertReplace,  TableTransactionActionType.UpdateReplace]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.UpsertReplace);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[1].Entity);
    }
    
    [Fact]
    public void GivenUpsertReplaceAndUpdateMergeItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ThrowsNotSupportedException()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpsertReplace, TableTransactionActionType.UpdateMerge]
        ).ToList();
        
        // Act
        var exception = Assert.Throws<NotSupportedException>(() => transactions
            .DistinctTransactionActionsByPrimaryKey().ToList());
        
        // Assert
        exception
            .Message
            .Should()
            .Be(MergeActionNotSupportedError);
    }
    
    [Fact]
    public void GivenUpsertReplaceAndUpsertReplaceItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsUpsertReplaceCurrent()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpsertReplace,  TableTransactionActionType.UpsertReplace]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .Should()
            .Be(transactions[1]);
    }
    
    [Fact]
    public void GivenUpsertReplaceAndUpsertMergeItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ThrowsNotSupportedException()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpsertReplace, TableTransactionActionType.UpsertMerge]
        ).ToList();
        
        // Act
        var exception = Assert.Throws<NotSupportedException>(() => transactions
            .DistinctTransactionActionsByPrimaryKey().ToList());
        
        // Assert
        exception
            .Message
            .Should()
            .Be(MergeActionNotSupportedError);
    }
    
    [Fact]
    public void GivenUpsertReplaceAndDeleteItemTableTransactionAction_WhenDistinctTransactionActionsByPrimaryKey_ReturnsDeletePrevious()
    {
        // Arrange
        var transactions =  _fixture.CreateTableTransactionsConcurrency(
            [TableTransactionActionType.UpsertReplace,  TableTransactionActionType.Delete]
        ).ToList();
        
        // Act
        var result = transactions
            .DistinctTransactionActionsByPrimaryKey();
        
        // Assert
        var transaction = result
            .SingleOrDefault()?
            .SingleOrDefault();

        transaction
            .Should()
            .NotBeNull();
        
        transaction
            .ActionType
            .Should()
            .Be(TableTransactionActionType.Delete);
        
        transaction
            .Entity
            .Should()
            .Be(transactions[0].Entity);
    }
    
    #endregion
}
