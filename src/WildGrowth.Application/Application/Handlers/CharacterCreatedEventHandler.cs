using MediatR;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Entities.Tables;
using WildGrowth.Domain.Domain.Events;

namespace WildGrowth.Application.Application.Handlers;

/// <summary>
///     Handles the event of a <see cref="Character"/> being created.
/// </summary>
public class CharacterCreatedEventHandler : INotificationHandler<CharacterCreatedEvent>
{
    private readonly IUserCharacterRelationRepository _userCharacterRelationRepository;

    public CharacterCreatedEventHandler(IUserCharacterRelationRepository userCharacterRelationRepository)
    {
        _userCharacterRelationRepository = userCharacterRelationRepository;
    }

    /// <inheritdoc />
    public Task Handle(CharacterCreatedEvent notification, CancellationToken cancellationToken = default)
        => _userCharacterRelationRepository.CreateAsync(
            UserCharacterRelation.Create(
                notification.UserId,
                notification.CharacterId,
                notification.CharacterName),
            cancellationToken);
}
