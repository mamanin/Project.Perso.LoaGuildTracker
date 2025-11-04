namespace WildGrowth.Constants;

/// <summary>
///     Constants for roles.
/// </summary>
public static class Roles
{
    /// <summary>
    ///     Role for self user.
    /// </summary>
    public const string UserDefault = nameof(UserDefault);

    /// <summary>
    ///     Role for configuration reader.
    /// </summary>
    public const string ConfigurationReader = nameof(ConfigurationReader);

    /// <summary>
    ///     Default role for character management.
    /// </summary>
    public const string CharacterDefault = nameof(CharacterDefault);

    /// <summary>
    ///     Default role for guild management.
    /// </summary>
    public const string GuildDefault = nameof(GuildDefault);

    /// <summary>
    ///     Role for character owner.
    /// </summary>
    public const string CharacterOwner = nameof(CharacterOwner);

    /// <summary>
    ///     Role for character owner in a guild.
    /// </summary>
    public const string GuildCharacterOwner = nameof(GuildCharacterOwner);

    /// <summary>
    ///     Role for guild event owner.
    /// </summary>
    public const string GuildEventOwner = nameof(GuildEventOwner);

    /// <summary>
    ///     Role for guild member.
    /// </summary>
    public const string GuildMember = nameof(GuildMember);

    /// <summary>
    ///     Role for guild owner.
    /// </summary>
    public const string GuildOwner = nameof(GuildOwner);
}
