using System.Text.Json.Serialization;

namespace WildGrowth.BusinessEvents.Abstractions;

/// <summary>
///     Event that can be published and subscribed to.
/// </summary>
public abstract class BusinessEvent
{
    /// <summary>
    ///     The name of the event.
    /// </summary>
    public abstract string EventName { get; }

    /// <summary>
    ///     Timestamp of the event.
    /// </summary>
    [JsonPropertyName("_ts")]
    public long Timestamp { get; private set; } = DateTimeOffset.Now.ToUnixTimeSeconds();
}
