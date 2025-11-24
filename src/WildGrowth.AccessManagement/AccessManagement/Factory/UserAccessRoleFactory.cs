using WildGrowth.Constants;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.AccessManagement.Factory;

/// <summary>
///     Interface to create <see cref="UserAccessRole"/> from <see cref="DomainEvent"/>.
/// </summary>
public interface IUserAccessRoleFactory
{
    /// <summary>
    ///     Create <see cref="UserAccessRole"/> from <see cref="DomainEvent"/>.
    /// </summary>
    /// <param name="event"></param>
    /// <returns></returns>
    UserAccessRole[] Build(DomainEvent @event);

    /// <summary>
    ///     Create <see cref="UserAccessRole"/> from <see cref="DomainEvent"/> for removing.
    /// </summary>
    /// <param name="event"></param>
    /// <returns></returns>
    string[] GetRelatedPaths(DomainEvent @event);
}

/// <summary>
///     Factory to create <see cref="UserAccessRole"/> from <see cref="DomainEvent"/>.
/// </summary>
public class UserAccessRoleFactory : IUserAccessRoleFactory
{
    /// <inheritdoc />
    public UserAccessRole[] Build(DomainEvent @event)
        => @event switch
        {
            UserCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, "/wdg/users", [Roles.UserDefault]),
                UserAccessRole.Create(e.UserId, "/wdg/configs", [Roles.ConfigurationReader]),
                UserAccessRole.Create(e.UserId, "/wdg/characters", [Roles.CharacterDefault]),
                UserAccessRole.Create(e.UserId, "/wdg/guilds", [Roles.GuildDefault])
            ],
            CharacterCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/wdg/characters/{e.CharacterId}", [Roles.CharacterOwner])
            ],
            GuildCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/wdg/guilds/{e.GuildId}", [Roles.GuildOwner, Roles.GuildMember])
            ],
            GuildRegistrationCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/wdg/guilds/{e.GuildId}", [Roles.GuildMember])
            ],
            GuildCharacterRegistrationCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/wdg/guilds/{e.GuildId}/characters/{e.CharacterId}", [Roles.GuildCharacterOwner])
            ],
            _ => []
        };

    /// <inheritdoc />
    public string[] GetRelatedPaths(DomainEvent @event)
        => @event switch
        {
            GuildCharacterRegistrationRemovedEvent e =>
            [
                $"/wdg/guilds/{e.GuildId}/characters/{e.CharacterId}".Replace("/", "%2F")
            ],
            _ => []
        };
}
