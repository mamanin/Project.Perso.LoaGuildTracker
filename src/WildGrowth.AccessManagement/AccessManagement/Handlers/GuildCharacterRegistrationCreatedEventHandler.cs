using MediatR;
using WildGrowth.AccessManagement.Factory;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildCharacterRegistrationCreatedEvent"/>.
/// </summary>
public class GuildCharacterRegistrationCreatedEventHandler : INotificationHandler<GuildCharacterRegistrationCreatedEvent>
{
    private readonly IUserAccessRoleFactory _userAccessRoleFactory;
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public GuildCharacterRegistrationCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory,
        IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleFactory = userAccessRoleFactory;
        _userAccessRoleRepository = userAccessRoleRepository;
    }

    /// <inheritdoc />
    public Task Handle(GuildCharacterRegistrationCreatedEvent notification, CancellationToken cancellationToken = default)
        => _userAccessRoleRepository.CreateManyAsync(
            _userAccessRoleFactory.Create(notification),
            cancellationToken
        );
}
