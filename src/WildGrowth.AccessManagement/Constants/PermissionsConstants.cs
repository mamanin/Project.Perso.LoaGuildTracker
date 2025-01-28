namespace WildGrowth.AccessManagement.Constants;

/// <summary>
///     Constants for permissions.
/// </summary>
public static class PermissionsConstants
{
    // Config permissions
    public const string ConfigRaids = "config:raid";
    public const string ConfigClasses = "config:classes";
    
    // User permissions
    public const string UserSelf = "user:me";
    
    // Character permissions
    public const string CharacterBase = "character";
    public const string CharacterTracker = "character:tracker";
    
    // Guild permissions
    public const string GuildBase = "guild";
    public const string GuildRegister = "guild:register";
    public const string GuildCode = "guild:code";
    public const string GuildTracker = "guild:tracker";
    public const string GuildPubSubToken = "guild:pubsub:token";
    public const string GuildCharacter = "guild:character";
    public const string GuildCharacterRegister = "guild:character:register";
}
