using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.EventHandlers;

/// <summary>
///     Handler for <see cref="CharacterCreatedEvent"/>.
/// </summary>
public class CharacterCreatedEventHandler : INotificationHandler<CharacterCreatedEvent>
{
    private readonly IUserCharacterRelationRepository _userCharacterRelationRepository;

    public CharacterCreatedEventHandler(IUserCharacterRelationRepository userCharacterRelationRepository)
    {
        _userCharacterRelationRepository = userCharacterRelationRepository ?? throw new ArgumentNullException(nameof(userCharacterRelationRepository));
    }

    /// <inheritdoc />
    public Task HandleAsync(CharacterCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        _userCharacterRelationRepository.Create(
            UserCharacterRelation.Create(
                notification.UserId,
                notification.CharacterId,
                notification.CharacterName)
        );

        return Task.CompletedTask;
    }
}
