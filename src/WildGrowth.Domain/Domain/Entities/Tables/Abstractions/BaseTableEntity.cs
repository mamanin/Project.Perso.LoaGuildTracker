using Azure;
using Azure.Data.Tables;

namespace WildGrowth.Domain.Entities.Tables.Abstractions;

/// <summary>
///     Base table entity.
/// </summary>
public class BaseTableEntity : ITableEntity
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
