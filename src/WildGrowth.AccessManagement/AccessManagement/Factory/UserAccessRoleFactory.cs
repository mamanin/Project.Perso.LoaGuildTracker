using WildGrowth.Configuration.Constants;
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
                UserAccessRole.Create(e.UserId, $"/{RoutesSegments.GroupPath}/{RoutesSegments.Users}", [Roles.UserDefault]),
                UserAccessRole.Create(e.UserId, $"/{RoutesSegments.GroupPath}/{RoutesSegments.Configuration}", [Roles.ConfigurationReader]),
                UserAccessRole.Create(e.UserId, $"/{RoutesSegments.GroupPath}/{RoutesSegments.Characters}", [Roles.CharacterDefault]),
                UserAccessRole.Create(e.UserId, $"/{RoutesSegments.GroupPath}/{RoutesSegments.Guilds}", [Roles.GuildDefault])
            ],
            CharacterCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/{RoutesSegments.GroupPath}/{RoutesSegments.Characters}/{e.CharacterId}", [Roles.CharacterOwner])
            ],
            GuildCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/{RoutesSegments.GroupPath}/{RoutesSegments.Guilds}/{e.GuildId}", [Roles.GuildOwner, Roles.GuildMember]),
            ],
            GuildRegistrationCreatedEvent e =>
            [
                UserAccessRole.Create(e.UserId, $"/{RoutesSegments.GroupPath}/{RoutesSegments.Guilds}/{e.GuildId}", [Roles.GuildMember])
            ],
            GuildCharacterRegistrationCreatedEvent e =>
            [
                UserAccessRole.Create(
                    e.UserId,
                    $"/{RoutesSegments.GroupPath}/{RoutesSegments.Guilds}/{e.GuildId}/{RoutesSegments.Characters}/{e.CharacterId}",
                    [Roles.GuildCharacterOwner])
            ],
            _ => []
        };

    /// <inheritdoc />
    public string[] GetRelatedPaths(DomainEvent @event)
        => @event switch
        {
            GuildCharacterRegistrationRemovedEvent e =>
            [
                $"/{RoutesSegments.GroupPath}/{RoutesSegments.Guilds}/{e.GuildId}/{RoutesSegments.Characters}/{e.CharacterId}"
                    .Replace("/", "%2F")
            ],
            _ => []
        };
}
