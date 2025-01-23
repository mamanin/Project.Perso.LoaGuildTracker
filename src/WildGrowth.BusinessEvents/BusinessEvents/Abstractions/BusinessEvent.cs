using System.Text.Json.Serialization;

namespace WildGrowth.BusinessEvents.BusinessEvents.Abstractions;

/// <summary>
///     Represents an event that can be published and subscribed to.
/// </summary>
public abstract class BusinessEvent
{
    /// <summary>
    ///     The name of the event.
    /// </summary>
    public abstract string EventName { get; protected set; }
    
    /// <summary>
    ///     Timestamp of the event.
    /// </summary>
    [JsonPropertyName("_ts")]
    public DateTimeOffset? Timestamp { get; private set; } = DateTimeOffset.Now;
}
