using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to reset the weekly tracker for updated characters.
/// </summary>
public class CharacterTrackerResetCommand : ICommand<Unit>;

/// <summary>
///     Handler for the <see cref="CharacterTrackerResetCommand"/>.
/// </summary>
public class CharacterTrackerResetCommandHandler : ICommandHandler<CharacterTrackerResetCommand, Unit>
{
    private readonly IEntityAuditTrailRepository _entityAuditTrailRepository;

    public CharacterTrackerResetCommandHandler(IEntityAuditTrailRepository entityAuditTrailRepository)
    {
        _entityAuditTrailRepository = entityAuditTrailRepository;
    }

    /// <inheritdoc />
    public async Task<Unit> HandleAsync(CharacterTrackerResetCommand command, CancellationToken cancellationToken = default)
    {
        var entities = await _entityAuditTrailRepository.ListSinceAsync(
            nameof(Character),
            DateTimeOffset.Now.AddDays(-7),
            cancellationToken
        );

        // TODO: send events

        return Unit.Value;
    }
}
