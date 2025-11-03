using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;

namespace WildGrowth.Application.Behaviors;

/// <summary>
///     Behavior for managing access control for Discord envelope commands.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class DiscordAccessManagementBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IDiscordEnvelopeCommand<TResult>
    where TResult : DiscordResult
{
    /// <inheritdoc />
    protected override ValueTask BeforeAsync(TCommand request, CancellationToken cancellationToken = default)
        => ValueTask.CompletedTask;
}
