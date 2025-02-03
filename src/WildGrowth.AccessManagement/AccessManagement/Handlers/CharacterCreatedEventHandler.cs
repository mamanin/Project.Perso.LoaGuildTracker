using WildGrowth.AccessManagement.Factory;
using WildGrowth.AccessManagement.Handlers.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="CharacterCreatedEvent"/>.
/// </summary>
public class CharacterCreatedEventHandler : CreateUserAccessRoleEventHandler<CharacterCreatedEvent>
{
    public CharacterCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory, 
        IUserAccessRoleRepository userAccessRoleRepository)
        : base(userAccessRoleFactory, userAccessRoleRepository) { }
}
