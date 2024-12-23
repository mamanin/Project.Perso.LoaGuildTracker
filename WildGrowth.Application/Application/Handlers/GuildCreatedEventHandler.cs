using MediatR;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Events;

namespace WildGrowth.Application.Application.Handlers;

/// <summary>
///     Handles the event of a <see cref="Character"/> being created.
/// </summary>
public class GuildCreatedEventHandler : INotificationHandler<GuildCreatedEvent>
{
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;
    
    public GuildCreatedEventHandler(IGuildSharedCodeRepository guildSharedCodeRepository)
    {
        _guildSharedCodeRepository = guildSharedCodeRepository;
    }

    /// <inheritdoc />
    public Task Handle(GuildCreatedEvent notification, CancellationToken cancellationToken = default)
        => _guildSharedCodeRepository.CreateAsync(
            GuildSharedCode.Create(
                notification.GuildId,
                notification.GuildName),
            cancellationToken);
}
