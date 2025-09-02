using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Domain.Events;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Registration of a user to a guild.
/// </summary>
public record UserGuildRelation : NotifyingTableEntity
{
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public Guid UserId
    {
        get => Guid.Parse(PartitionKey);
        init => PartitionKey = value.ToString();
    }

    /// <summary>
    ///     Identifier of the guild.
    /// </summary>
    public Guid GuildId
    {
        get => Guid.Parse(RowKey);
        init => RowKey = value.ToString();
    }

    /// <summary>
    ///     Pseudo of the user.
    /// </summary>
    public required string Pseudo { get; init; }

    /// <summary>
    ///     Name of the guild.
    /// </summary>
    public required string GuildName { get; init; }

    /// <summary>
    ///     Color of the user in the guild tracker display.
    /// </summary>
    public string? Color { get; init; }

    /// <summary>
    ///     Order of the user in the guild tracker display.
    /// </summary>
    public required int Order { get; init; }

    /// <summary>
    ///     Is the user an administrator of the guild.
    /// </summary>
    public required bool IsAdministrator { get; init; }

    /// <summary>
    ///     Create a new <see cref="GuildSharedCode"/>.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="guildId"></param>
    /// <param name="pseudo"></param>
    /// <param name="guildName"></param>
    /// <param name="order"></param>
    /// <param name="isAdmin"></param>
    /// <returns></returns>
    public static UserGuildRelation Create(Guid userId, Guid guildId, string pseudo, string guildName, int order, bool isAdmin = false)
    {
        var relation = new UserGuildRelation
        {
            UserId = userId,
            GuildId = guildId,
            Pseudo = pseudo,
            GuildName = guildName,
            Order = order,
            IsAdministrator = isAdmin
        };

        relation.DomainEvents.Add(new GuildRegistrationCreatedEvent
        {
            UserId = relation.UserId,
            GuildId = relation.GuildId
        });

        return relation;
    }
}
