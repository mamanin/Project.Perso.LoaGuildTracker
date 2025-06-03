namespace WildGrowth.Core.Mediator;

/// <summary>
///     Represents the default command that can be handled by the mediator.
/// </summary>
/// <remarks>
///     Use this interface for configuring the mediator to handle commands.
///     To implement a command, use the <see cref="ICommand{TResult}" /> interface.
/// </remarks>
public interface ICommand : IRequest;

/// <summary>
///     Represents a command that can be handled by the mediator.
/// </summary>
/// <typeparam name="TResult"></typeparam>
public interface ICommand<out TResult>;

/// <summary>
///     Represents the default handler for a command.
/// </summary>
/// <remarks>
///     Use this interface for configuring the mediator.
///     To implement a command handler, use the <see cref="ICommandHandler{TCommand, TResult}" /> interface.
/// </remarks>
public interface ICommandHandler;

/// <summary>
///     Represents a handler for a command.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public interface ICommandHandler<in TCommand, TResult> : ICommandHandler
    where TCommand : ICommand<TResult>
{
    /// <summary>
    ///     Handles the command and returns a result.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
