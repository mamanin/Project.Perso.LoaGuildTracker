using WildGrowth.Domain.Domain.Entities.Abstractions;
using WildGrowth.Domain.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Domain.Events;

namespace WildGrowth.Domain.Domain.Entities.AppData;

/// <summary>
///     Represents the guild entity.
/// </summary>
public record Guild : DocumentEntity
{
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
    ///     EF Private constructor.
    /// </summary>
    private Guild() { }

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
}
