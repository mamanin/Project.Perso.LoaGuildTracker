using WildGrowth.AccessManagement.Factory;
using WildGrowth.AccessManagement.Handlers.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildRegistrationCreatedEvent"/>.
/// </summary>
public class GuildRegistrationCreatedEventHandler : CreateUserAccessRoleEventHandler<GuildRegistrationCreatedEvent>
{
    public GuildRegistrationCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory, 
        IUserAccessRoleRepository userAccessRoleRepository)
        : base(userAccessRoleFactory, userAccessRoleRepository) { }
}
