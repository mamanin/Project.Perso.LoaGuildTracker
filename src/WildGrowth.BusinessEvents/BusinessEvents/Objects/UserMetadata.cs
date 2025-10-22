namespace WildGrowth.BusinessEvents.Objects;

/// <summary>
///     Metadata about the user who triggered the <see cref="DiscordEnvelopeBusinessEvent"/>
/// </summary>
public struct UserMetadata
{
    /// <summary>
    ///     User ID of the user who triggered the event.
    /// </summary>
    public string? UserName { get; init; }
}
