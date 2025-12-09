using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Core.Mediator.Buses.Abstractions;

namespace WildGrowth.Core.Mediator.Buses.Executors;

/// <summary>
///     Executor for handling <see cref="ICommand"/>.
/// </summary>
internal interface ICommandHandlerExecutor<TResult>
{
    /// <summary>
    ///     Handles the <see cref="ICommand"/> by executing all registered <see cref="ICommandHandler{TCommand,TResult}"/>.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="serviceProvider"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> Handle(ICommand<TResult> command, IServiceProvider serviceProvider, CancellationToken cancellationToken = default);
}

/// <summary>
///     Implementation of <see cref="ICommandHandlerExecutor{TResult}"/> that execute <see cref="ICommandHandler{TCommand,TResult}"/>.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
internal class CommandHandlerExecutor<TCommand, TResult> : ICommandHandlerExecutor<TResult>
    where TCommand : ICommand<TResult>
{
    /// <inheritdoc />
    public Task<TResult> Handle(ICommand<TResult> command, IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        return serviceProvider
            .GetServices<IPipelineBehavior<TCommand, TResult>>()
            .Reverse()
            .Aggregate(
                (RequestHandlerDelegate<TResult>)Handler,
                (next, pipeline) => ct => pipeline.HandleAsync((TCommand)command, next, ct))
            (cancellationToken);

        Task<TResult> Handler(CancellationToken ct = default)
            => serviceProvider
                .GetRequiredService<ICommandHandler<TCommand, TResult>>()
                .HandleAsync((TCommand)command, ct);
    }
}
