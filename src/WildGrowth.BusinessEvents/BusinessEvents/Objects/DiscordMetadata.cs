namespace WildGrowth.BusinessEvents.Objects;

/// <summary>
///     Discord metadata for routing the <see cref="DiscordEnvelopeBusinessEvent" />.
/// </summary>
public struct DiscordMetadata
{
    /// <summary>
    ///     The target server ID.
    /// </summary>
    public string ServerId { get; init; }

    /// <summary>
    ///     The target channel ID.
    /// </summary>
    public string ChannelId { get; init; }

    /// <summary>
    ///     The target message ID.
    /// </summary>
    public string? MessageId { get; init; }
}
