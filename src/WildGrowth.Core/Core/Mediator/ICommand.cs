namespace WildGrowth.Core.Mediator;

/// <summary>
///     Interface for a command that can be handled by a <see cref="ICommandHandler{TCommand,TResult}"/>.
/// </summary>
/// <typeparam name="TResult"></typeparam>
public interface ICommand<out TResult> : IRequest<TResult>;

/// <summary>
///     Interface for a handler that processes a <see cref="ICommand{TResult}"/> and returns a <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public interface ICommandHandler<in TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    /// <summary>
    ///     Handles the specified <see cref="ICommand{TResult}"/> and returns a <typeparamref name="TResult"/>.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
