using MediatR;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Application.Services;
using WildGrowth.BusinessEvents.BusinessEvents;
using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Events;

namespace WildGrowth.Application.Application.Handlers;

/// <summary>
///     Handles the event of a <see cref="Character.Tracker"/> being updated.
/// </summary>
public class CharacterTrackerUpdatedEventHandler : INotificationHandler<CharacterTrackerUpdatedEvent>
{
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;
    private readonly IBusinessEventService _businessEventService;

    public CharacterTrackerUpdatedEventHandler(
        IGuildCharacterRelationRepository guildCharacterRelationRepository,
        IBusinessEventService businessEventService)
    {
        _guildCharacterRelationRepository = guildCharacterRelationRepository;
        _businessEventService = businessEventService;
    }

    /// <inheritdoc />
    public async Task Handle(CharacterTrackerUpdatedEvent notification, CancellationToken cancellationToken)
    {
        var relations = await _guildCharacterRelationRepository.GetByCharacterIdAsync(notification.CharacterId, cancellationToken);

        var tasks = relations.Select(x =>
            _businessEventService.PublishToChannelAsync(
                x.GuildId.ToString(),
                new GuildCharacterTrackerUpdatedEvent
                {
                    UserId = notification.UserId,
                    GuildId = x.GuildId,
                    CharacterId = notification.CharacterId,
                    TrackerItem = notification.TrackerItem
                },
                cancellationToken));
        
        await Task.WhenAll(tasks);
    }
}
