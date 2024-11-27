using System.Text.Json.Serialization;

namespace WildGrowth.BusinessEvents.BusinessEvents;

/// <summary>
///     Represents a business event.
/// </summary>
public abstract record BusinessEvent
{
    [JsonInclude]
    public abstract string EventName { get; }

    [JsonInclude]
    public Guid Id { get; private init; } = Guid.NewGuid();

    [JsonInclude]
    public DateTime CreationDate { get; private init; } = DateTime.UtcNow;
}


/// <summary>
///     Contains the names of the business events.
/// </summary>
public static class BusinessEventNames { }