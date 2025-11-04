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
            #region Core Roles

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

            #endregion

            #region User Roles

            {
                Roles.UserDefault, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.UserSelf, [ActionType.Create, ActionType.Update]
                    },
                    {
                        Permissions.UserPreferencesRaids, [ActionType.Update]
                    }
                }
            },

            #endregion

            #region Character Roles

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

            #endregion

            #region Guild Roles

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
                Roles.GuildOwner, new Dictionary<string, IReadOnlyCollection<ActionType>>
                {
                    {
                        Permissions.GuildCode, [ActionType.Get, ActionType.Update]
                    },
                    {
                        Permissions.GuildCharacter, [ActionType.Delete]
                    },
                    {
                        Permissions.GuildEvent, [ActionType.Create, ActionType.Update, ActionType.Delete]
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
                        Permissions.GuildCharacter, [ActionType.List]
                    },
                    {
                        Permissions.GuildEvent, [ActionType.List]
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
            }

            #endregion
        }.ToFrozenDictionary();
}
