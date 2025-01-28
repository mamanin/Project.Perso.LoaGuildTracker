using MediatR;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Entities.Tables;
using WildGrowth.Domain.Domain.Events;

namespace WildGrowth.Application.Application.Handlers;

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
        _userGuildRelationRepository = userGuildRelationRepository;
        _guildSharedCodeRepository = guildSharedCodeRepository;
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
