namespace WildGrowth.Constants;

/// <summary>
///     Constants for permissions.
/// </summary>
public static class Permissions
{
    // Config permissions
    public const string ConfigRaids = "config:raid";
    public const string ConfigClasses = "config:classes";

    // User permissions
    public const string UserSelf = "user:me";
    public const string UserPreferencesRaids = "user:preferences:raids";

    // Character permissions
    public const string Character = "character";
    public const string CharacterTracker = "character:tracker";
    public const string CharacterPreferencesTracker = "character:preferences:tracker";

    // Guild permissions
    public const string Guild = "guild";
    public const string GuildRegister = "guild:register";
    public const string GuildRegisterDiscordServer = "guild:register:discord:server";
    public const string GuildRegisterDiscordChannel = "guild:register:discord:channel";
    public const string GuildCode = "guild:code";
    public const string GuildTracker = "guild:tracker";
    public const string GuildPubSubToken = "guild:pubsub:token";
    public const string GuildCharacter = "guild:character";
    public const string GuildCharacterRegister = "guild:character:register";
}
