using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.EventHandlers;

/// <summary>
///     Handler for <see cref="GuildDiscordRegistrationCreatedEvent"/>.
/// </summary>
public class GuildDiscordRegistrationCreatedEventHandler : INotificationHandler<GuildDiscordRegistrationCreatedEvent>
{
    private readonly IEntityDiscordRelationRepository _entityDiscordRelationRepository;

    public GuildDiscordRegistrationCreatedEventHandler(IEntityDiscordRelationRepository entityDiscordRelationRepository)
    {
        _entityDiscordRelationRepository = entityDiscordRelationRepository ?? throw new ArgumentNullException(nameof(entityDiscordRelationRepository));
    }

    /// <inheritdoc />
    public Task HandleAsync(GuildDiscordRegistrationCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        _entityDiscordRelationRepository.Create(
            EntityDiscordRelation.Create(nameof(Guild), notification.ServerId, notification.GuildId)
        );

        return Task.CompletedTask;
    }
}
