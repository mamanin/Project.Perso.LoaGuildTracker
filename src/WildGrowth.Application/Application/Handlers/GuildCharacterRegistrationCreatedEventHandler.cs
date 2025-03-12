using MediatR;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.BusinessEvents;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.AppData;
using WildGrowth.Services;

namespace WildGrowth.Application.Handlers;

/// <summary>
///     Handler for <see cref="GuildCharacterRegistrationCreatedEvent"/>.
/// </summary>
public class GuildCharacterRegistrationCreatedEventHandler : INotificationHandler<GuildCharacterRegistrationCreatedEvent>
{
    private readonly ICharacterRepository _characterRepository;
    private readonly IBusinessEventService _businessEventService;

    public GuildCharacterRegistrationCreatedEventHandler(
        ICharacterRepository characterRepository,
        IBusinessEventService businessEventService)
    {
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
        _businessEventService = businessEventService ?? throw new ArgumentNullException(nameof(businessEventService));
    }

    /// <inheritdoc />
    public async Task Handle(GuildCharacterRegistrationCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        var character = await _characterRepository
            .GetAsync<CharacterDetailsPayload>(notification.CharacterId, cancellationToken);
        
        if (character is null)
            return;

        await _businessEventService.PublishToChannelAsync(
            notification.GuildId.ToString(),
            new GuildCharacterRegistrationCreatedBusinessEvent
            {
                UserId = notification.UserId,
                Character = character
            },
            cancellationToken);
    }
}
