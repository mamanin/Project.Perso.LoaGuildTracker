using WildGrowth.Domain.Entities.Tables.Abstractions;

namespace WildGrowth.Domain.Entities.Tables;

/// <summary>
///     Registration of an event to a guild.
/// </summary>
public record GuildEventRelation : NotifyingTableEntity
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
    ///     Identifier of the event.
    /// </summary>
    public required Guid EventId
    {
        get => Guid.Parse(RowKey);
        init => RowKey = value.ToString();
    }

    /// <summary>
    ///     THe title of the event.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    ///     The date of the event.
    /// </summary>
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    ///     Create a new <see cref="GuildEventRelation"/>.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="eventId"></param>
    /// <param name="title"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    public static GuildEventRelation Create(Guid guildId, Guid eventId, string title, DateTimeOffset date)
        => new()
        {
            GuildId = guildId,
            EventId = eventId,
            Title = title,
            Date = date
        };
}
