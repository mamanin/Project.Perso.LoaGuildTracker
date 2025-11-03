using WildGrowth.Domain.Entities.Tables.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Represents a relation between a Discord entity and a local entity.
/// </summary>
public record EntityDiscordRelation : NotifyingTableEntity
{
    /// <summary>
    ///     Type of the related entity.
    /// </summary>
    public required string EntityType
    {
        get => PartitionKey;
        init => PartitionKey = value;
    }

    /// <summary>
    ///     Identifier of the entity in the Discord system.
    /// </summary>
    public required string DiscordKey
    {
        get => RowKey;
        init => RowKey = value;
    }

    /// <summary>
    ///     Identifier of the related entity.
    /// </summary>
    public required Guid EntityId { get; init; }

    /// <summary>
    ///     Creates a new <see cref="EntityDiscordRelation" />.
    /// </summary>
    /// <param name="entityType"></param>
    /// <param name="discordKey"></param>
    /// <param name="entityId"></param>
    /// <returns></returns>
    public static EntityDiscordRelation Create(string entityType, string discordKey, Guid entityId)
        => new()
        {
            EntityType = entityType,
            DiscordKey = discordKey,
            EntityId = entityId
        };
}
