using WildGrowth.BusinessEvents;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.Tables;
using WildGrowth.Services;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to reset the weekly tracker for updated <see cref="Character"/>s.
/// </summary>
public class TrackersResetCommand : ICommand<Unit>;

/// <summary>
///     Handler for the <see cref="TrackersResetCommand"/>.
/// </summary>
public class TrackersResetCommandHandler : ICommandHandler<TrackersResetCommand, Unit>
{
    private readonly IEntityAuditTrailRepository _entityAuditTrailRepository;
    private readonly ICharacterTrackerResetQueueSenderService _sender;

    private const int MessagesPerBatch = 5;
    private const int MessageDelayInSeconds = 15;

    public TrackersResetCommandHandler(
        IEntityAuditTrailRepository entityAuditTrailRepository,
        ICharacterTrackerResetQueueSenderService characterTrackerResetQueueSenderService)
    {
        _entityAuditTrailRepository = entityAuditTrailRepository ?? throw new ArgumentNullException(nameof(entityAuditTrailRepository));
        _sender = characterTrackerResetQueueSenderService ?? throw new ArgumentNullException(nameof(characterTrackerResetQueueSenderService));
    }

    /// <inheritdoc />
    public async Task<Unit> HandleAsync(TrackersResetCommand command, CancellationToken cancellationToken = default)
    {
        var entities = await _entityAuditTrailRepository.ListSinceAsync(
            nameof(Character),
            DateTimeOffset.Now.AddDays(-7),
            cancellationToken
        );

        await _sender.SendMessagesAsync(
            entities.Select(entity => new CharacterTrackerResetBusinessEvent
            {
                CharacterId = entity.EntityId
            }),
            numberPerBatch: MessagesPerBatch,
            batchDelay: MessageDelayInSeconds,
            cancellationToken: cancellationToken
        );

        return Unit.Value;
    }
}
