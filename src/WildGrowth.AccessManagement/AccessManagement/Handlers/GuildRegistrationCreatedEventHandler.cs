using WildGrowth.AccessManagement.Factory;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildRegistrationCreatedEvent" />.
/// </summary>
public class GuildRegistrationCreatedEventHandler : INotificationHandler<GuildRegistrationCreatedEvent>
{
    private readonly IUserAccessRoleFactory _userAccessRoleFactory;
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public GuildRegistrationCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory,
        IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleFactory = userAccessRoleFactory ?? throw new ArgumentNullException(nameof(userAccessRoleFactory));
        _userAccessRoleRepository = userAccessRoleRepository ?? throw new ArgumentNullException(nameof(userAccessRoleRepository));
    }

    /// <inheritdoc />
    public Task HandleAsync(GuildRegistrationCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        _userAccessRoleRepository.CreateMany(
            _userAccessRoleFactory.Create(notification)
        );

        return Task.CompletedTask;
    }
}
