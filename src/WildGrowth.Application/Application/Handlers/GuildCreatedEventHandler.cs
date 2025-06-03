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
public class GuildCreatedEventHandler : INotificationHandler<GuildCreatedEvent>
{
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;

    public GuildCreatedEventHandler(
        IUserGuildRelationRepository userGuildRelationRepository,
        IGuildSharedCodeRepository guildSharedCodeRepository)
    {
        _userGuildRelationRepository = userGuildRelationRepository ?? throw new ArgumentNullException(nameof(userGuildRelationRepository));
        _guildSharedCodeRepository = guildSharedCodeRepository ?? throw new ArgumentNullException(nameof(guildSharedCodeRepository));
    }

    /// <inheritdoc />
    public Task HandleAsync(GuildCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        _userGuildRelationRepository.Create(
            UserGuildRelation.Create(
                notification.UserId,
                notification.GuildId,
                notification.Pseudo,
                notification.GuildName,
                0,
                true)
        );

        _guildSharedCodeRepository.Create(
            GuildSharedCode.Create(
                notification.GuildId,
                notification.GuildName)
        );

        return Task.CompletedTask;
    }
}
