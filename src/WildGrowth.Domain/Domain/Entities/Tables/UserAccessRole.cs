using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Domain.Entities.Abstractions;

namespace WildGrowth.Domain.Domain.Entities.Tables;

/// <summary>
///     Represents the user access roles.
/// </summary>
public record UserAccessRole : DomainEntity, ITableEntity
{
    /// <inheritdoc />
    public string PartitionKey { get; set; } = string.Empty;

    /// <inheritdoc />
    public string RowKey { get; set; } = string.Empty;

    /// <inheritdoc />
    public DateTimeOffset? Timestamp { get; set; }

    /// <inheritdoc />
    public ETag ETag { get; set; }
    
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId
    {
        get => Guid.Parse(PartitionKey);
        init => PartitionKey = value.ToString();
    }

    /// <summary>
    ///     Path to the resource.
    /// </summary>
    public required string Path
    {
        get => RowKey;
        init => RowKey = value;
    }
    
    /// <summary>
    ///     Roles of the user.
    /// </summary>
    public required string[] Roles { get; set; }
}
