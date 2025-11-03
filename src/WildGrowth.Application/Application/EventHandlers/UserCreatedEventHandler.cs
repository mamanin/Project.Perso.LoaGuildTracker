using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.EventHandlers;

/// <summary>
///     Handler for <see cref="UserCreatedEvent"/>.
/// </summary>
public class UserCreatedEventHandler : INotificationHandler<UserCreatedEvent>
{
    private readonly IEntityDiscordRelationRepository _entityDiscordRelationRepository;

    public UserCreatedEventHandler(IEntityDiscordRelationRepository entityDiscordRelationRepository)
    {
        _entityDiscordRelationRepository = entityDiscordRelationRepository ?? throw new ArgumentNullException(nameof(entityDiscordRelationRepository));
    }

    /// <inheritdoc />
    public Task HandleAsync(UserCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        _entityDiscordRelationRepository.Create(
            EntityDiscordRelation.Create(nameof(User), notification.Pseudo, notification.UserId)
        );

        return Task.CompletedTask;
    }
}
