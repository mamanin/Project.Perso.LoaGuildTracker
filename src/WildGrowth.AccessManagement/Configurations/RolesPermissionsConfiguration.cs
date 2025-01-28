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
                RolesConstants.ConfigurationReader, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Get raids configuration
                        PermissionsConstants.ConfigRaids, [ActionType.Get]
                    },
                    {
                        // Get classes configuration
                        PermissionsConstants.ConfigClasses, [ActionType.Get]
                    }
                }
            },
            {
                RolesConstants.CharacterDefault, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // List and create characters
                        PermissionsConstants.CharacterBase, [ActionType.List, ActionType.Create]
                    }
                }
            },
            {
                RolesConstants.GuildDefault, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // List and create guilds
                        PermissionsConstants.GuildBase, [ActionType.List, ActionType.Create]
                    },
                    {
                        // Register to a guild
                        PermissionsConstants.GuildRegister, [ActionType.Create]
                    }
                }
            },
            {
                RolesConstants.UserSelf, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Get and update user info
                        PermissionsConstants.UserSelf, [ActionType.Create, ActionType.Update]
                    }
                }
            },
            {
                RolesConstants.CharOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Get base info, update and delete character
                        PermissionsConstants.CharacterBase, [ActionType.Get, ActionType.Update, ActionType.Delete]
                    },
                    {
                        // Update character tracker
                        PermissionsConstants.CharacterTracker, [ActionType.Update]
                    }
                }
            },
            {
                RolesConstants.GuildMember, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Get guild base info
                        PermissionsConstants.GuildBase, [ActionType.Get]
                    },
                    {
                        // Get guild shared code
                        PermissionsConstants.GuildCode, [ActionType.Get]
                    },
                    {
                        // List guild tracker
                        PermissionsConstants.GuildTracker, [ActionType.List]
                    },
                    {
                        // Get pubsub token for the guild
                        PermissionsConstants.GuildPubSubToken, [ActionType.Get]
                    },
                    {
                        // Register character in the guild
                        PermissionsConstants.GuildCharacterRegister, [ActionType.Create]
                    }
                }
            },
            {
                RolesConstants.GuildCharOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Delete character from the guild
                        PermissionsConstants.GuildCharacter, [ActionType.Delete]
                    }
                }
            },
            {
                RolesConstants.GuildOwner, new Dictionary<string, IEnumerable<ActionType>>
                {
                    {
                        // Delete all characters in the guild
                        PermissionsConstants.GuildCharacter, [ActionType.Delete]
                    }
                }
            }
        }.ToFrozenDictionary();
}
