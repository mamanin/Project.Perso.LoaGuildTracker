using WildGrowth.Core.Mediator.Busses;

namespace WildGrowth.Core.Mediator.Abstractions;

/// <summary>
///     Represents a command that can be handled by the <see cref="RequestBus"/>.
/// </summary>
/// <typeparam name="TResult"></typeparam>
public interface ICommand<out TResult> : IRequest<TResult>;

/// <summary>
///     Represents the default handler for a command.
/// </summary>
/// <remarks>
///     This interface is used for configuring the <see cref="Wolverine"/>.
///     To implement a <see cref="ICommand{TResult}"/> handler, use the <see cref="ICommandHandler{TCommand, TResult}" /> interface.
/// </remarks>
public interface ICommandHandler;

/// <summary>
///     Represents a handler for a command.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
/// TODO: remark on wolverine workflow
public interface ICommandHandler<in TCommand, TResult> : ICommandHandler
    where TCommand : ICommand<TResult>
{
    /// <summary>
    ///     Handles the <see cref="ICommand{TResult}"/> and returns a result.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
