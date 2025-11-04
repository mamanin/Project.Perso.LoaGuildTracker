using System.Text.Json.Serialization;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Events;

namespace WildGrowth.Domain.Entities.AppData;

/// <summary>
///     The event entity.
/// </summary>
public record Event : DocumentEntity
{
    // EF Private constructor.
    private Event() { }

    /// <inheritdoc />
    public override DocumentType DocumentType { get; protected init; } = DocumentType.EventDocument;

    /// <summary>
    ///     Identifier of the event.
    /// </summary>
    public Guid EventId
    {
        get => DocumentId;
        init => DocumentId = value;
    }

    /// <summary>
    ///     The identifier of the guild the event belongs to.
    /// </summary>
    public required Guid GuildId { get; init; }

    /// <summary>
    ///     Title of the event.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    ///     The description of the event.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    ///     The date when the event is scheduled.
    /// </summary>
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    ///     The identifier of the user who created the event.
    /// </summary>
    public required Guid CreatedBy { get; init; }

    /// <summary>
    ///     The time-to-live of the event in the Azure Ccsmos db.
    /// </summary>
    /// <remarks>
    ///     The event will be automatically deleted after <see cref="Event.Date"/> + <c>7</c> days.
    /// </remarks>
    [JsonPropertyName("ttl")]
    public required long TimeToLive { get; init; }

    /// <summary>
    ///     Create a new <see cref="Event"/>.
    /// </summary>
    /// <param name="guildId"></param>
    /// <param name="title"></param>
    /// <param name="description"></param>
    /// <param name="date"></param>
    /// <param name="userId"></param>
    /// <returns></returns>
    public static Event Create(Guid guildId, string title, string description, DateTimeOffset date, Guid userId)
    {
        var @event = new Event
        {
            EventId = Guid.NewGuid(),
            GuildId = guildId,
            Title = title,
            Description = description,
            Date = date,
            CreatedBy = userId,
            TimeToLive = date.AddDays(7).ToUnixTimeSeconds()
        };

        @event.DomainEvents.Add(new GuildEventCreatedEvent
        {
            EventId = @event.EventId,
            UserId = @event.CreatedBy,
            GuildId = @event.GuildId,
            Description = @event.Description,
            Title = @event.Title,
            ScheduledDate = @event.Date,
        });

        return @event;
    }
}
