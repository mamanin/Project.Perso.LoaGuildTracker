namespace WildGrowth.BusinessEvents.Objects;

/// <summary>
///     Metadata about the user who triggered the <see cref="DiscordEnvelopeBusinessEvent"/>
/// </summary>
public struct UserMetadata
{
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    ///     Name of the user.
    /// </summary>
    public string? Name { get; init; }
}
