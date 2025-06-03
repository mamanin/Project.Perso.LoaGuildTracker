using WildGrowth.BusinessEvents;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;
using WildGrowth.Services;

namespace WildGrowth.Application.Handlers;

/// <summary>
///     Handles the event of a <see cref="Character.Tracker" /> being updated.
/// </summary>
public class CharacterTrackerUpdatedEventHandler : INotificationHandler<CharacterTrackerUpdatedEvent>
{
    private readonly IBusinessEventService _businessEventService;
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;

    public CharacterTrackerUpdatedEventHandler(
        IGuildCharacterRelationRepository guildCharacterRelationRepository,
        IBusinessEventService businessEventService)
    {
        _guildCharacterRelationRepository = guildCharacterRelationRepository ?? throw new ArgumentNullException(nameof(guildCharacterRelationRepository));
        _businessEventService = businessEventService ?? throw new ArgumentNullException(nameof(businessEventService));
    }

    /// <inheritdoc />
    public async Task HandleAsync(CharacterTrackerUpdatedEvent notification, CancellationToken cancellationToken = default)
    {
        var relations = await _guildCharacterRelationRepository
            .GetByCharacterIdAsync(notification.CharacterId, cancellationToken);

        var tasks = relations.Select(x =>
            _businessEventService.PublishToChannelAsync(
                x.GuildId.ToString(),
                new GuildCharacterTrackerUpdatedBusinessEvent
                {
                    UserId = notification.UserId,
                    GuildId = x.GuildId,
                    CharacterId = notification.CharacterId,
                    TrackerItem = notification.TrackerItem
                },
                cancellationToken)
        );

        await Task.WhenAll(tasks);
    }
}
