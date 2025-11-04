using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.EventHandlers;

/// <summary>
///     Handler for <see cref="GuildEventCreatedEvent"/>.
/// </summary>
public class GuildEventCreatedEventHandler : INotificationHandler<GuildEventCreatedEvent>
{
    private readonly IGuildEventRelationRepository _guildEventRelationRepository;

    public GuildEventCreatedEventHandler(IGuildEventRelationRepository guildEventRelationRepository)
    {
        _guildEventRelationRepository = guildEventRelationRepository;
    }

    /// <inheritdoc />
    public Task HandleAsync(GuildEventCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        _guildEventRelationRepository.Create(
            GuildEventRelation.Create(
                notification.GuildId,
                notification.EventId,
                notification.Title,
                notification.ScheduledDate
            )
        );

        return Task.CompletedTask;
    }
}
