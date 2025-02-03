using MediatR;
using WildGrowth.AccessManagement.Factory;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildRegistrationCreatedEvent"/>.
/// </summary>
public class GuildRegistrationCreatedEventHandler : INotificationHandler<GuildRegistrationCreatedEvent>
{
    private readonly IUserAccessRoleFactory _userAccessRoleFactory;
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public GuildRegistrationCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory,
        IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleFactory = userAccessRoleFactory;
        _userAccessRoleRepository = userAccessRoleRepository;
    }

    /// <inheritdoc />
    public Task Handle(GuildRegistrationCreatedEvent notification, CancellationToken cancellationToken = default)
        => _userAccessRoleRepository.CreateManyAsync(
            _userAccessRoleFactory.Create(notification),
            cancellationToken
        );
}
