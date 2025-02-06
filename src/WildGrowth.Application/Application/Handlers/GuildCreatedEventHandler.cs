using MediatR;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Handlers;

/// <summary>
///     Handles the event of a <see cref="Character"/> being created.
/// </summary>
public class GuildCreatedEventHandler : INotificationHandler<GuildCreatedEvent>
{
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;

    public GuildCreatedEventHandler(
        IUserGuildRelationRepository userGuildRelationRepository,
        IGuildSharedCodeRepository guildSharedCodeRepository)
    {
        _userGuildRelationRepository = userGuildRelationRepository ?? throw new ArgumentNullException(nameof(userGuildRelationRepository));
        _guildSharedCodeRepository = guildSharedCodeRepository ?? throw new ArgumentNullException(nameof(guildSharedCodeRepository));
    }

    /// <inheritdoc />
    public async Task Handle(GuildCreatedEvent notification, CancellationToken cancellationToken = default)
    {
        var userGuildRelationTask = _userGuildRelationRepository.CreateAsync(
            UserGuildRelation.Create(
                notification.UserId,
                notification.GuildId,
                notification.Pseudo,
                notification.GuildName,
                0,
                true),
            cancellationToken);

        var guildSharedCodeTask = _guildSharedCodeRepository.CreateAsync(
            GuildSharedCode.Create(
                notification.GuildId,
                notification.GuildName),
            cancellationToken);

        await Task.WhenAll(userGuildRelationTask, guildSharedCodeTask);
    }
}
