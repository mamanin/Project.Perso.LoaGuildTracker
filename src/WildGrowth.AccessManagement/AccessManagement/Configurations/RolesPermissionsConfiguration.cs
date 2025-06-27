using System.Collections.Frozen;
using WildGrowth.AccessManagement.Types;
using WildGrowth.Constants;

namespace WildGrowth.AccessManagement.Configurations;

/// <summary>
///     Configuration for roles permissions.
/// </summary>
public static class RolesPermissionsConfiguration
{
    /// <summary>
    ///     Definition of roles permissions.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, IReadOnlyDictionary<string, IReadOnlyCollection<ActionType>>> RolesPermissionsDefinition =
        new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyCollection<ActionType>>>
        {
            {
                Roles.ConfigurationReader, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.ConfigRaids, [ActionType.Get]
                    },
                    {
                        Permissions.ConfigClasses, [ActionType.Get]
                    }
                }
            },
            {
                Roles.CharacterDefault, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.Character, [ActionType.List, ActionType.Create]
                    },
                    {
                        Permissions.CharacterTracker, [ActionType.List]
                    },
                    {
                        Permissions.CharacterPreferencesTracker, [ActionType.List]
                    }
                }
            },
            {
                Roles.GuildDefault, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.Guild, [ActionType.List, ActionType.Create]
                    },
                    {
                        Permissions.GuildRegister, [ActionType.Create]
                    }
                }
            },
            {
                Roles.UserDefault, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.UserSelf, [ActionType.Create, ActionType.Update]
                    },
                    {
                        Permissions.UserPreferences, [ActionType.Get, ActionType.Update]
                    }
                }
            },
            {
                Roles.CharacterOwner, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.Character, [ActionType.Get, ActionType.Update, ActionType.Delete]
                    },
                    {
                        Permissions.CharacterTracker, [ActionType.Update]
                    },
                    {
                        Permissions.CharacterPreferencesTracker, [ActionType.Update]
                    }
                }
            },
            {
                Roles.GuildMember, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.Guild, [ActionType.Get]
                    },
                    {
                        Permissions.GuildCode, [ActionType.Get]
                    },
                    {
                        Permissions.GuildCharacter, [ActionType.List]
                    },
                    {
                        Permissions.GuildTracker, [ActionType.List]
                    },
                    {
                        Permissions.GuildPubSubToken, [ActionType.Get]
                    },
                    {
                        Permissions.GuildCharacterRegister, [ActionType.Create]
                    }
                }
            },
            {
                Roles.GuildCharacterOwner, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.GuildCharacter, [ActionType.Delete]
                    }
                }
            },
            {
                Roles.GuildOwner, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.GuildCharacter, [ActionType.Delete]
                    }
                }
            }
        }.ToFrozenDictionary();
}
