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
    UserAccessRole[] Create(DomainEvent @event);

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
    public UserAccessRole[] Create(DomainEvent @event)
        => @event switch
        {
            UserCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, "/api/users", [Roles.UserDefault]),
                UserAccessRole.Create(e.UserId, "/api/configs", [Roles.ConfigurationReader]),
                UserAccessRole.Create(e.UserId, "/api/characters", [Roles.CharacterDefault]),
                UserAccessRole.Create(e.UserId, "/api/guilds", [Roles.GuildDefault])
            ],
            CharacterCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/api/characters/{e.CharacterId}", [Roles.CharacterOwner])
            ],
            GuildCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/api/guilds/{e.GuildId}", [Roles.GuildOwner, Roles.GuildMember])
            ],
            GuildRegistrationCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/api/guilds/{e.GuildId}", [Roles.GuildMember])
            ],
            GuildCharacterRegistrationCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/api/guilds/{e.GuildId}/characters/{e.CharacterId}", [Roles.GuildCharacterOwner])
            ],
            GuildEventCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/api/guilds/{e.GuildId}/events/{e.EventId}", [Roles.GuildEventOwner])
            ],
            _ => []
        };

    /// <inheritdoc />
    public string[] GetRelatedPaths(DomainEvent @event)
        => @event switch
        {
            GuildCharacterRegistrationRemovedEvent e =>
            [
                $"/api/guilds/{e.GuildId}/characters/{e.CharacterId}".Replace("/", "%2F")
            ],
            _ => []
        };
}
