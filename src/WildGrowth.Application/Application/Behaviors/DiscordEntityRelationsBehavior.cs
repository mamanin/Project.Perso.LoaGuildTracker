using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Behaviors;

/// <summary>
///     Behavior for injecting entity relations in <see cref="IDiscordEnvelopeCommand{TResult}"/>.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class DiscordEntityRelationsBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IDiscordEnvelopeCommand<TResult>
    where TResult : DiscordResult
{
    private readonly IEntityDiscordRelationRepository _entityDiscordRelationRepository;

    public DiscordEntityRelationsBehavior(IEntityDiscordRelationRepository entityDiscordRelationRepository)
    {
        _entityDiscordRelationRepository = entityDiscordRelationRepository ?? throw new ArgumentNullException(nameof(entityDiscordRelationRepository));
    }

    /// <inheritdoc />
    protected override async ValueTask BeforeAsync(TCommand request, CancellationToken cancellationToken = default)
    {
        var userKey = request.UserMetadata.Name;
        var guildKey = request.DiscordMetadata.ServerId;

        var ids = await Task.WhenAll(
            _entityDiscordRelationRepository.GetAsync(nameof(User), userKey, cancellationToken),
            _entityDiscordRelationRepository.GetAsync(nameof(Guild), guildKey, cancellationToken)
        );

        request
            .EntityRelations
            .InjectIds(ids[0]?.EntityId, ids[1]?.EntityId);
    }
}
