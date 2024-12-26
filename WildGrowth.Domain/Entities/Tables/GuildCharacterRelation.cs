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
    public string PartitionKey { get; set; } = string.Empty;

    /// <inheritdoc />
    public string RowKey { get; set; } = string.Empty;

    /// <inheritdoc />
    public DateTimeOffset? Timestamp { get; set; }

    /// <inheritdoc />
    public ETag ETag { get; set; }

    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public required Guid GuildId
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
    ///     Identifier of the user.
    /// </summary>
    public required Guid UserId { get; init; }

    /// <summary>
    ///     Pseudo of the user.
    /// </summary>
    public required string Pseudo { get; init; }

    /// <summary>
    ///     Order of the user in the guild tracker display.
    /// </summary>
    public required int Order { get; init; }

    /// <summary>
    ///     Create a new <see cref="GuildCharacterRelation"/>.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="characterId"></param>
    /// <param name="characterName"></param>
    /// <param name="userId"></param>
    /// <param name="userPseudo"></param>
    /// <param name="order"></param>
    /// <returns></returns>
    public static GuildCharacterRelation Create(
        Guid guildId,
        Guid characterId,
        string characterName,
        Guid userId,
        string userPseudo,
        int order)
        => new()
        {
            GuildId = guildId,
            CharacterId = characterId,
            CharacterName = characterName,
            UserId = userId,
            Pseudo = userPseudo,
            Order = order
        };
}
