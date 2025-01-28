using System.Collections.Frozen;
using WildGrowth.AccessManagement.Constants;
using WildGrowth.AccessManagement.Types;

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
                        // Get raids configuration
                        Permissions.ConfigRaids, [ActionType.Get]
                    },
                    {
                        // Get classes configuration
                        Permissions.ConfigClasses, [ActionType.Get]
                    }
                }
            },
            {
                Roles.CharacterDefault, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // List and create characters
                        Permissions.CharacterBase, [ActionType.List, ActionType.Create]
                    }
                }
            },
            {
                Roles.GuildDefault, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // List and create guilds
                        Permissions.GuildBase, [ActionType.List, ActionType.Create]
                    },
                    {
                        // Register to a guild
                        Permissions.GuildRegister, [ActionType.Create]
                    }
                }
            },
            {
                Roles.UserSelf, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Get and update user info
                        Permissions.UserSelf, [ActionType.Create, ActionType.Update]
                    }
                }
            },
            {
                Roles.CharOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Get base info, update and delete character
                        Permissions.CharacterBase, [ActionType.Get, ActionType.Update, ActionType.Delete]
                    },
                    {
                        // Update character tracker
                        Permissions.CharacterTracker, [ActionType.Update]
                    }
                }
            },
            {
                Roles.GuildMember, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Get guild base info
                        Permissions.GuildBase, [ActionType.Get]
                    },
                    {
                        // Get guild shared code
                        Permissions.GuildCode, [ActionType.Get]
                    },
                    {
                        // List guild tracker
                        Permissions.GuildTracker, [ActionType.List]
                    },
                    {
                        // Get pubsub token for the guild
                        Permissions.GuildPubSubToken, [ActionType.Get]
                    },
                    {
                        // Register character in the guild
                        Permissions.GuildCharacterRegister, [ActionType.Create]
                    }
                }
            },
            {
                Roles.GuildCharOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Delete character from the guild
                        Permissions.GuildCharacter, [ActionType.Delete]
                    }
                }
            },
            {
                Roles.GuildOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Delete all characters in the guild
                        Permissions.GuildCharacter, [ActionType.Delete]
                    }
                }
            }
        }.ToFrozenDictionary();
}
