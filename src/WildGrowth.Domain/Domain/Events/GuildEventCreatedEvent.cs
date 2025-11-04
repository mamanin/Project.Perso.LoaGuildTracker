using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Domain.Events;

/// <summary>
///     Event triggered when a <see cref="Event"/> being created.
/// </summary>
public class GuildEventCreatedEvent : DomainEvent
{
    /// <summary>
    ///     The identifier of the created event.
    /// </summary>
    public required Guid EventId { get; init; }

    /// <summary>
    ///     The identifier of the user who created the event.
    /// </summary>
    public required Guid UserId { get; init; }

    /// <summary>
    ///     The identifier of the guild the created event belongs to.
    /// </summary>
    public required Guid GuildId { get; init; }
    
    /// <summary>
    ///     Description of the created event.
    /// </summary>
    public required string Description { get; init; }
    
    /// <summary>
    ///     The title of the created event.
    /// </summary>
    public required string Title { get; init; }

    /// <summary>
    ///     The scheduled date of the created event.
    /// </summary>
    public required DateTimeOffset ScheduledDate { get; init; }
}
