using WildGrowth.BusinessEvents;
using WildGrowth.BusinessEvents.Payloads;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.AppData;
using WildGrowth.Services;

namespace WildGrowth.Application.EventHandlers;

/// <summary>
///     Handler for <see cref="GuildCharacterRegistrationCreatedEvent"/>.
/// </summary>
public class GuildCharacterRegistrationCreatedEventHandler : INotificationHandler<GuildCharacterRegistrationCreatedEvent>
{
    private readonly IWebPubSubService _webPubSubService;
    private readonly ICharacterRepository _characterRepository;

    public GuildCharacterRegistrationCreatedEventHandler(
        ICharacterRepository characterRepository,
        IWebPubSubService webPubSubService)
    {
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
        _webPubSubService = webPubSubService ?? throw new ArgumentNullException(nameof(webPubSubService));
    }

    /// <inheritdoc />
    public async Task HandleAsync(GuildCharacterRegistrationCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository
            .GetAsync<CharacterDetailsPayload>(notification.CharacterId, cancellationToken);

        if (character is null)
            return;

        await _webPubSubService.PublishToChannelAsync(
            notification.GuildId.ToString(),
            new GuildCharacterRegistrationCreatedBusinessEvent
            {
                UserId = notification.UserId,
                Character = character
            },
            cancellationToken
        );
    }
}
