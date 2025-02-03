using WildGrowth.AccessManagement.Factory;
using WildGrowth.AccessManagement.Handlers.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildCharacterRegistrationRemovedEvent"/>.
/// </summary>
public class GuildCharacterRegistrationRemovedEventHandler : RemoveUserAccessRoleEventHandler<GuildCharacterRegistrationRemovedEvent>
{
    public GuildCharacterRegistrationRemovedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory, 
        IUserAccessRoleRepository userAccessRoleRepository)
        : base(userAccessRoleFactory, userAccessRoleRepository) { }
}
