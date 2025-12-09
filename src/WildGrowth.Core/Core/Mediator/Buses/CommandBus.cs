using WildGrowth.Core.Mediator.Buses.Executors;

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
        return Executor(cancellationToken);

        Task<TResult> Executor(CancellationToken ct = default)
        {
            var executorType = typeof(CommandHandlerExecutor<,>).MakeGenericType(command.GetType(), typeof(TResult));
            var executor = (ICommandHandlerExecutor<TResult>)
                (Activator.CreateInstance(executorType) ?? throw new InvalidOperationException($"Could not create wrapper for type {command.GetType()}"));

            return executor.Handle(command, _serviceProvider, ct);
        }
    }
}
