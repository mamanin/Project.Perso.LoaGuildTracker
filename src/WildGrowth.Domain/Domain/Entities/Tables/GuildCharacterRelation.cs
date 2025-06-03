using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Domain.Events;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Represents a registration of a character to a guild.
/// </summary>
public record GuildCharacterRelation : NotifyingTableEntity
{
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
    ///     Create a new <see cref="GuildCharacterRelation" />.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="characterId"></param>
    /// <param name="characterName"></param>
    /// <param name="userId"></param>
    /// <returns></returns>
    public static GuildCharacterRelation Create(
        Guid guildId,
        Guid characterId,
        string characterName,
        Guid userId)
    {
        var relation = new GuildCharacterRelation
        {
            GuildId = guildId,
            CharacterId = characterId,
            CharacterName = characterName,
            UserId = userId
        };

        relation.DomainEvents.Add(new GuildCharacterRegistrationCreatedEvent
        {
            UserId = relation.UserId,
            GuildId = relation.GuildId,
            CharacterId = relation.CharacterId
        });

        return relation;
    }

    /// <summary>
    ///     Delete the <see cref="GuildCharacterRelation" />.
    /// </summary>
    /// <returns></returns>
    public GuildCharacterRelation Delete()
    {
        DomainEvents.Add(new GuildCharacterRegistrationRemovedEvent
        {
            UserId = UserId,
            GuildId = GuildId,
            CharacterId = CharacterId
        });

        return this;
    }
}
