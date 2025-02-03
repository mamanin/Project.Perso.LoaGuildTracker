using WildGrowth.AccessManagement.Factory;
using WildGrowth.AccessManagement.Handlers.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildCharacterRegistrationCreatedEvent"/>.
/// </summary>
public class GuildCharacterRegistrationCreatedEventHandler : CreateUserAccessRoleEventHandler<GuildCharacterRegistrationCreatedEvent>
{
    public GuildCharacterRegistrationCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory, 
        IUserAccessRoleRepository userAccessRoleRepository)
        : base(userAccessRoleFactory, userAccessRoleRepository) { }
}
