using WildGrowth.AccessManagement.Factory;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

/// <summary>
///     Handler for <see cref="GuildCreatedEvent" />.
/// </summary>
public class GuildCreatedEventHandler : INotificationHandler<GuildCreatedEvent>
{
    private readonly IUserAccessRoleFactory _userAccessRoleFactory;
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public GuildCreatedEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory,
        IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleFactory = userAccessRoleFactory ?? throw new ArgumentNullException(nameof(userAccessRoleFactory));
        _userAccessRoleRepository = userAccessRoleRepository ?? throw new ArgumentNullException(nameof(userAccessRoleRepository));
    }

    /// <inheritdoc />
    public Task HandleAsync(GuildCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        _userAccessRoleRepository.CreateMany(
            _userAccessRoleFactory.Create(notification)
        );

        return Task.CompletedTask;
    }
}
