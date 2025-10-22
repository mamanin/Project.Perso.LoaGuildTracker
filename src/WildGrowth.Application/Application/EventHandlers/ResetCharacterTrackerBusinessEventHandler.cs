using WildGrowth.BusinessEvents;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;
using WildGrowth.Services;

namespace WildGrowth.Application.EventHandlers;

/// <summary>
///     Handler for <see cref="CharacterTrackerResetEvent"/>.
/// </summary>
public class ResetCharacterTrackerBusinessEventHandler : INotificationHandler<CharacterTrackerResetEvent>
{
    private readonly IWebPubSubService _webPubSubService;
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;

    public ResetCharacterTrackerBusinessEventHandler(
        IGuildCharacterRelationRepository guildCharacterRelationRepository,
        IWebPubSubService webPubSubService)
    {
        _guildCharacterRelationRepository = guildCharacterRelationRepository ?? throw new ArgumentNullException(nameof(guildCharacterRelationRepository));
        _webPubSubService = webPubSubService ?? throw new ArgumentNullException(nameof(webPubSubService));
    }

    /// <inheritdoc />
    public async Task HandleAsync(CharacterTrackerResetEvent notification, CancellationToken cancellationToken = default)
    {
        var relations = await _guildCharacterRelationRepository
            .ListByCharacterIdAsync(notification.CharacterId, cancellationToken);

        var tasks = relations.Select(x =>
            _webPubSubService.PublishToChannelAsync(
                x.GuildId.ToString(),
                new GuildCharacterTrackerResetBusinessEvent
                {
                    UserId = notification.UserId,
                    GuildId = x.GuildId,
                    CharacterId = notification.CharacterId,
                    Tracker = notification.Tracker
                },
                cancellationToken)
        );

        await Task.WhenAll(tasks);
    }
}
