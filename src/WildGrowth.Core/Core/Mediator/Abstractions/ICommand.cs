using WildGrowth.Core.Mediator.Busses;

namespace WildGrowth.Core.Mediator.Abstractions;

// TODO: doc
public interface ICommand;

/// <summary>
///     Represents a command that can be handled by the <see cref="RequestBus"/>.
/// </summary>
/// <typeparam name="TResult"></typeparam>
public interface ICommand<out TResult> : ICommand, IRequest<TResult>;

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
/// <remarks>
///     <see cref="Wolverine"/> <b>does not</b> implement strict interface segregation for command handlers.
///     It works using <b>code generation</b> so any methods naming convention will work.
///     <para>
///         For more details on the <b>rules and conventions for lifecycle namings</b> see the
///         <see href="https://wolverinefx.net/guide/handlers">Wolverine handlers documentation</see>.
///     </para>
/// </remarks>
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
