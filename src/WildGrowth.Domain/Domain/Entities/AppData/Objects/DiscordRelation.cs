namespace WildGrowth.Domain.Entities.AppData.Objects;

/// <summary>
///     Discord metadata for routing messages.
/// </summary>
public class DiscordRelation
{
    /// <summary>
    ///     The target server ID.
    /// </summary>
    public required string ServerId { get; init; }

    /// <summary>
    ///     The target channel ID.
    /// </summary>
    public required string ChannelId { get; set; }
}
