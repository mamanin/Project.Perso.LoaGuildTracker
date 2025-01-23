using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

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
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId
    {
        get => Guid.Parse(PartitionKey);
        init => PartitionKey = value.ToString();
    }

    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public required Guid CharacterId
    {
        get => Guid.Parse(RowKey);
        init => RowKey = value.ToString();
    }

    /// <summary>
    ///     Name of the character.
    /// </summary>
    public required string CharacterName { get; init; }

    /// <summary>
    ///     Create a new <see cref="UserCharacterRelation"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="characterId"></param>
    /// <param name="characterName"></param>
    /// <returns></returns>
    public static UserCharacterRelation Create(Guid userId, Guid characterId, string characterName)
        => new()
        {
            UserId = userId,
            CharacterId = characterId,
            CharacterName = characterName
        };
}
