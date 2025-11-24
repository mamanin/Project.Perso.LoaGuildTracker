using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData.Objects;
using WildGrowth.Domain.Events;

namespace WildGrowth.Domain.Entities.AppData;

/// <summary>
///     The guild entity.
/// </summary>
public record Guild : DocumentEntity
{
    // EF Private constructor.
    private Guild() { }

    /// <inheritdoc />
    public override DocumentType DocumentType { get; protected init; } = DocumentType.GuildDocument;

    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public Guid GuildId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    /// <summary>
    ///     Name of the guild.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Guild master of the guild.
    /// </summary>
    public Guid Owner { get; init; }

    /// <summary>
    ///     Guild Discord metadata for routing messages.
    /// </summary>
    public DiscordRelation? DiscordRelation { get; set; }

    /// <summary>
    ///     Create a new <see cref="Guild"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="pseudo"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    public static Guild Create(Guid userId, string pseudo, string name)
    {
        var guild = new Guild
        {
            GuildId = Guid.NewGuid(),
            Name = name,
            Owner = userId
        };

        guild.DomainEvents.Add(new GuildCreatedEvent
        {
            UserId = guild.Owner,
            GuildId = guild.GuildId,
            Pseudo = pseudo,
            GuildName = guild.Name
        });

        return guild;
    }

    /// <summary>
    ///     Register the Discord server and channel for the <see cref="Guid"/>.
    /// </summary>
    /// <param name="serverId"></param>
    /// <param name="channelId"></param>
    public void RegisterDiscordServer(string serverId, string channelId)
    {
        DiscordRelation = new DiscordRelation
        {
            ServerId = serverId,
            ChannelId = channelId
        };

        DomainEvents.Add(new GuildDiscordRegistrationCreatedEvent
        {
            GuildId = GuildId,
            ServerId = DiscordRelation.ServerId
        });
    }

    /// <summary>
    ///     Register the Discord channel for the <see cref="Guid"/>.
    /// </summary>
    /// <param name="channelId"></param>
    /// <exception cref="InvalidOperationException"></exception>
    public void RegisterDiscordChannel(string channelId)
    {
        ArgumentNullException.ThrowIfNull(DiscordRelation);

        DiscordRelation.ChannelId = channelId;
    }
}
