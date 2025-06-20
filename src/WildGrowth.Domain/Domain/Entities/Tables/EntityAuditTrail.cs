using WildGrowth.Domain.Entities.Tables.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Represents a heartbeat entity for tracking entities.
/// </summary>
public record EntityAuditTrail : NotifyingTableEntity
{
    /// <summary>
    ///     Type of the entity being tracked.
    /// </summary>
    public required string EntityType
    {
        get => PartitionKey;
        init => PartitionKey = value;
    }

    /// <summary>
    ///     Timestamp of the last update to the entity.
    /// </summary>
    public required long LastUpdated
    {
        get => long.Parse(RowKey);
        init => RowKey = value.ToString();
    }

    /// <summary>
    ///     Identifier of the entity being tracked.
    /// </summary>
    public required Guid EntityId { get; init; }

    /// <summary>
    ///     Create a new <see cref="EntityAuditTrail"/>.
    /// </summary>
    /// <param name="entityType"></param>
    /// <param name="lastUpdated"></param>
    /// <param name="entityId"></param>
    /// <returns></returns>
    public static EntityAuditTrail Create(string entityType, DateTimeOffset lastUpdated, Guid entityId)
        => new()
        {
            EntityType = entityType,
            LastUpdated = lastUpdated.ToUnixTimeSeconds(),
            EntityId = entityId
        };
}
