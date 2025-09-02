using WildGrowth.Domain.Entities.Tables.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     The shared code to register to a guild.
/// </summary>
public record GuildSharedCode : NotifyingTableEntity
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
    public required Guid SharedCode
    {
        get => Guid.Parse(RowKey);
        init => RowKey = value.ToString();
    }

    /// <summary>
    ///     Name of the guild.
    /// </summary>
    public required string GuildName { get; init; }

    /// <summary>
    ///     Create a new <see cref="GuildSharedCode"/>.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="guildName"></param>
    /// <returns></returns>
    public static GuildSharedCode Create(Guid guildId, string guildName)
        => new()
        {
            GuildId = guildId,
            SharedCode = Guid.NewGuid(),
            GuildName = guildName
        };
}
