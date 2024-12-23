using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Represents a registration of a character to a guild.
/// </summary>
public record GuildCharacterRelation : DomainEntity, ITableEntity
{
    /// <inheritdoc />
    public required string PartitionKey { get; set; }

    /// <inheritdoc />
    public required string RowKey { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? Timestamp { get; set; }

    /// <inheritdoc />
    public ETag ETag { get; set; }

    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public Guid GuildId
    {
        get => Guid.Parse(PartitionKey);
        init => PartitionKey = value.ToString();
    }

    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public Guid CharacterId
    {
        get => Guid.Parse(RowKey);
        init => RowKey = value.ToString();
    }

    /// <summary>
    ///     Name of the character.
    /// </summary>
    public required string CharacterName { get; init; }

    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    ///     Pseudo of the user.
    /// </summary>
    public required string Pseudo { get; init; }

    /// <summary>
    ///     Order of the user in the guild tracker display.
    /// </summary>
    public required int Order { get; init; }
}
