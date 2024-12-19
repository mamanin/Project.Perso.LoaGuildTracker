using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Entities.Relations;

/// <summary>
///     Represents a registration of a user to a character.
/// </summary>
public record UserCharacterRelation : DomainEntity, ITableEntity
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
    ///     Identifies the user.
    /// </summary>
    public Guid UserId
    {
        get => Guid.Parse(PartitionKey);
        init => PartitionKey = value.ToString();
    }

    /// <summary>
    ///     Identifies the character.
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
}
