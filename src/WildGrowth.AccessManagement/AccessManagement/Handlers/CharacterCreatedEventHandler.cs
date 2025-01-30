using MediatR;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers;

public class CharacterCreatedEventHandler : INotificationHandler<CharacterCreatedEvent>
{
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public CharacterCreatedEventHandler(IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleRepository = userAccessRoleRepository;
    }

    /// <inheritdoc />
    public Task Handle(CharacterCreatedEvent notification, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
