using FluentValidation;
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
public class ResetTrackersCommand : ICommand<Unit>;

/// <summary>
///     Validator for the <see cref="ResetTrackersCommand"/>.
/// </summary>
public class ResetTrackersCommandValidator : AbstractValidator<ResetTrackersCommand>;

/// <summary>
///     Handler for the <see cref="ResetTrackersCommand"/>.
/// </summary>
public class ResetTrackersCommandHandler : ICommandHandler<ResetTrackersCommand, Unit>
{
    private readonly IEntityAuditTrailRepository _entityAuditTrailRepository;
    private readonly IResetCharacterTrackerSenderService _sender;

    private const int MessagesPerBatch = 5;
    private const int MessageDelayInSeconds = 15;

    public ResetTrackersCommandHandler(
        IEntityAuditTrailRepository entityAuditTrailRepository,
        IResetCharacterTrackerSenderService resetCharacterTrackerSenderService)
    {
        _entityAuditTrailRepository = entityAuditTrailRepository ?? throw new ArgumentNullException(nameof(entityAuditTrailRepository));
        _sender = resetCharacterTrackerSenderService ?? throw new ArgumentNullException(nameof(resetCharacterTrackerSenderService));
    }

    /// <inheritdoc />
    public async Task<Unit> HandleAsync(ResetTrackersCommand command, CancellationToken cancellationToken = default)
    {
        var entities = await _entityAuditTrailRepository.ListSinceAsync(
            nameof(Character),
            DateTimeOffset.Now.AddDays(-7),
            cancellationToken
        );

        await _sender.SendMessagesAsync(
            entities.Select(entity => new ResetCharacterTrackerBusinessEvent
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
