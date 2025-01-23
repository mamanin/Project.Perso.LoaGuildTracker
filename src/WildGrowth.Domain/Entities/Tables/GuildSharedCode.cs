using Azure;
using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Represents the shared code to register to a guild.
/// </summary>
public record GuildSharedCode : DomainEntity, ITableEntity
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
    ///     Name of the guild.
    /// </summary>
    public required string GuildName
    {
        get => RowKey;
        init => RowKey = value;
    }

    /// <summary>
    ///     Identifier of the character.
    /// </summary>
    public required Guid SharedCode { get; set; }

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
            GuildName = guildName,
            SharedCode = Guid.NewGuid(),
        };
}
