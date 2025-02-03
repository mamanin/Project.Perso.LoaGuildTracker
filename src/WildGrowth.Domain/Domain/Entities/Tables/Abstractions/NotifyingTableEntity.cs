using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Abstractions;

namespace WildGrowth.Domain.Entities.Tables.Abstractions;

/// <summary>
///     Represents a notifying table entity.
/// </summary>
public record NotifyingTableEntity : DomainEntity, ITableEntity
{
    /// <inheritdoc />
    public string PartitionKey { get; set; } = string.Empty;

    /// <inheritdoc />
    public string RowKey { get; set; } = string.Empty;

    /// <inheritdoc />
    public DateTimeOffset? Timestamp { get; set; }

    /// <inheritdoc />
    public ETag ETag { get; set; }
}
