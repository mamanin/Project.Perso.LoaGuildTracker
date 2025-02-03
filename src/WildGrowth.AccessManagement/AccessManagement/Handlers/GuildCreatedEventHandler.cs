using WildGrowth.AccessManagement.Factory;
using WildGrowth.AccessManagement.Handlers.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildCreatedEvent"/>.
/// </summary>
public class GuildCreatedEventHandler : UserAccessRoleEventHandler<GuildCreatedEvent>
{
    public GuildCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory, 
        IUserAccessRoleRepository userAccessRoleRepository)
        : base(userAccessRoleFactory, userAccessRoleRepository) { }
}
