using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Handlers;

/// <summary>
///     Handles the event of a <see cref="Character" /> being created.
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
