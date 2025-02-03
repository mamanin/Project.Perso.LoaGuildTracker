using MediatR;
using WildGrowth.AccessManagement.Factory;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.AccessManagement.Handlers.Abstractions;

/// <summary>
///     Class to handle <see cref="DomainEvent"/> and create <see cref="UserAccessRole"/>.
/// </summary>
/// <typeparam name="T"></typeparam>
public class CreateUserAccessRoleEventHandler<T> : INotificationHandler<T> where T : DomainEvent
{
    private readonly IUserAccessRoleFactory _userAccessRoleFactory;
    private readonly IUserAccessRoleRepository _userAccessRoleRepository;

    public CreateUserAccessRoleEventHandler(
        IUserAccessRoleFactory userAccessRoleFactory,
        IUserAccessRoleRepository userAccessRoleRepository)
    {
        _userAccessRoleFactory = userAccessRoleFactory;
        _userAccessRoleRepository = userAccessRoleRepository;
    }

    /// <inheritdoc />
    public Task Handle(T notification, CancellationToken cancellationToken = default)
        => _userAccessRoleRepository.CreateManyAsync(
            _userAccessRoleFactory.Create(notification),
            cancellationToken
        );
}
