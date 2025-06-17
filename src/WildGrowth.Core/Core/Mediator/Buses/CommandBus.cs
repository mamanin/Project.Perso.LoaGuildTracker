using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Core.Mediator.Buses.Abstractions;

namespace WildGrowth.Core.Mediator.Buses;

/// <summary>
///     Interface for a query bus that allows invoking <see cref="IQuery{TResult}"/> using the registered <see cref="ICommandHandler{TQuery, TResult}"/>.
/// </summary>
public interface ICommandBus
{
    /// <summary>
    ///     Invokes a command of type <typeparamref name="TCommand"/> using the registered <see cref="ICommandHandler{TCommand, TResult}"/>, and returns a result of type <typeparamref name="TResult"/>.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TCommand"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <returns></returns>
    Task<TResult> InvokeAsync<TCommand, TResult>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand<TResult>;
}

/// <summary>
///     Bus for invoking <see cref="ICommand{TResult}"/> using the registered <see cref="ICommandHandler{TCommand, TResult}"/>.
/// </summary>
public class CommandBus : ICommandBus
{
    private readonly IServiceProvider _serviceProvider;

    public CommandBus(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <inheritdoc />
    public Task<TResult> InvokeAsync<TCommand, TResult>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand<TResult>
    {
        return _serviceProvider
            .GetServices<IPipelineBehavior<TCommand, TResult>>()
            .Reverse()
            .Aggregate(
                (RequestHandlerDelegate<TResult>)Handler,
                (next, pipeline) => ct => pipeline.HandleAsync(command, next, ct))
            (cancellationToken);

        Task<TResult> Handler(CancellationToken ct = default)
            => _serviceProvider
                .GetRequiredService<ICommandHandler<TCommand, TResult>>()
                .HandleAsync(command, ct);
    }
}
