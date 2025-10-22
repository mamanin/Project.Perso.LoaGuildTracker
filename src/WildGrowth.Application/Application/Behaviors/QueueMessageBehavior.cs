using FluentValidation;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;

namespace WildGrowth.Application.Behaviors;

/// <summary>
///     Behavior for validating queue message commands.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class QueueMessageBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IQueueMessageCommand<TResult>
{
    private readonly IValidator<TCommand> _validator;

    public QueueMessageBehavior(IValidator<TCommand> validator)
    {
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    /// <inheritdoc />
    protected override async ValueTask BeforeAsync(TCommand request, CancellationToken cancellationToken = default)
        => await _validator.ValidateAndThrowAsync(request, cancellationToken);
}
