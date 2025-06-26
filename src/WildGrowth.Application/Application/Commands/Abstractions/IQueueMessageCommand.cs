using System.Text.Json.Serialization;
using WildGrowth.Application.Behaviors;
using WildGrowth.Core.Mediator;

namespace WildGrowth.Application.Commands.Abstractions;

/// <summary>
///     Commands interface for queue messages.
/// </summary>
/// <typeparam name="TResult"></typeparam>
/// <remarks>
///     Command received from a queue message.
///     Behaved by the <see cref="QueueMessageBehavior{TCommand,TResult}"/>.
/// </remarks>
public interface IQueueMessageCommand<out TResult> : ICommand<TResult>
{
    /// <summary>
    ///     Name of the event that this command represents.
    /// </summary>
    public string EventName { get; }
}
