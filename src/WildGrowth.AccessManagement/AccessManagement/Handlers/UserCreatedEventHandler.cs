using WildGrowth.AccessManagement.Factory;
using WildGrowth.AccessManagement.Handlers.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="UserCreatedEvent"/>.
/// </summary>
public class UserCreatedEventHandler : CreateUserAccessRoleEventHandler<UserCreatedEvent>
{
    public UserCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory,
        IUserAccessRoleRepository userAccessRoleRepository)
        : base(userAccessRoleFactory, userAccessRoleRepository) { }
}
