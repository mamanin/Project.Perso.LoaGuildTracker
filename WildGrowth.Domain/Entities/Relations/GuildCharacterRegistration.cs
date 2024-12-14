namespace WildGrowth.Domain.Entities.Relations;

/// <summary>
///     Represents a registration of a character to a guild.
/// </summary>
public record GuildCharacterRegistration
{
    /// <summary>
    ///     Identifies the user.
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    ///     Identifies the guild.
    /// </summary>
    public Guid GuildId { get; init; }

    /// <summary>
    ///     Identifies the character.
    /// </summary>
    public Guid CharacterId { get; init; }
}
