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
    public static readonly FrozenDictionary<string, IDictionary<string, IEnumerable<ActionType>>> RolesPermissionsDefinition =
        new Dictionary<string, IDictionary<string, IEnumerable<ActionType>>>
        {
            {
                Roles.ConfigurationReader, new Dictionary<string, IEnumerable<ActionType>>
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
                Roles.CharacterDefault, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        Permissions.Character, [ActionType.List, ActionType.Create]
                    }
                }
            },
            {
                Roles.GuildDefault, new Dictionary<string, IEnumerable<ActionType>>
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
                Roles.UserBase, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        Permissions.UserSelf, [ActionType.Create, ActionType.Update]
                    }
                }
            },
            {
                Roles.CharacterOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        Permissions.Character, [ActionType.Get, ActionType.Update, ActionType.Delete]
                    },
                    {
                        Permissions.CharacterTracker, [ActionType.Update]
                    }
                }
            },
            {
                Roles.GuildMember, new Dictionary<string, IEnumerable<ActionType>>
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
                Roles.GuildCharacterOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        Permissions.GuildCharacter, [ActionType.Delete]
                    }
                }
            },
            {
                Roles.GuildOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        Permissions.GuildCharacter, [ActionType.Delete]
                    }
                }
            }
        }.ToFrozenDictionary();
}
