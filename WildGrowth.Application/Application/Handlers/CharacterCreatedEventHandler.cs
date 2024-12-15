using MediatR;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Repositories.Relations;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Relations;
using WildGrowth.Domain.Events;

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
    public async Task Handle(CharacterCreatedEvent notification, CancellationToken cancellationToken = default)
        => await _userCharacterRelationRepository.CreateAsync(
            notification.MapTo<UserCharacterRelation>(),
            cancellationToken);
}
