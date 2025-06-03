using WildGrowth.AccessManagement.Factory;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildCharacterRegistrationRemovedEvent" />.
/// </summary>
public class GuildCharacterRegistrationRemovedEventHandler : INotificationHandler<GuildCharacterRegistrationRemovedEvent>
{
    private readonly IUserAccessRoleFactory _userAccessRoleFactory;
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public GuildCharacterRegistrationRemovedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory,
        IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleFactory = userAccessRoleFactory ?? throw new ArgumentNullException(nameof(userAccessRoleFactory));
        _userAccessRoleRepository = userAccessRoleRepository ?? throw new ArgumentNullException(nameof(userAccessRoleRepository));
    }

    /// <inheritdoc />
    public async Task HandleAsync(GuildCharacterRegistrationRemovedEvent notification, CancellationToken cancellationToken = default)
    {
        var result = await _userAccessRoleRepository.GetUserAccessRolesWithBaseAsync(
            notification.UserId,
            _userAccessRoleFactory.GetRelatedPaths(notification),
            cancellationToken
        );

        _userAccessRoleRepository.RemoveMany(result);
    }
}
