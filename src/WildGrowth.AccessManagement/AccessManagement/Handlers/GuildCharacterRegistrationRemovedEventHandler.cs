using MediatR;
using WildGrowth.AccessManagement.Factory;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildCharacterRegistrationRemovedEvent"/>.
/// </summary>
public class GuildCharacterRegistrationRemovedEventHandler : INotificationHandler<GuildCharacterRegistrationRemovedEvent>
{
    private readonly IUserAccessRoleFactory _userAccessRoleFactory;
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public GuildCharacterRegistrationRemovedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory,
        IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleFactory = userAccessRoleFactory;
        _userAccessRoleRepository = userAccessRoleRepository;
    }

    /// <inheritdoc />
    public Task Handle(GuildCharacterRegistrationRemovedEvent notification, CancellationToken cancellationToken = default)
        => _userAccessRoleRepository.RemoveManyAsync(
            _userAccessRoleFactory.Create(notification),
            cancellationToken
        );
}
