using WildGrowth.Core.Mediator.Busses;

namespace WildGrowth.Core.Mediator.Abstractions;

/// <summary>
///     Represents a request that can be handled by the <see cref="RequestBus"/>.
/// </summary>
/// <typeparam name="TResult"></typeparam>
/// <remarks>
///     Use this interface for configuring the <see cref="RequestBus"/> this is an abstraction for <see cref="IQuery{TResult}"/> and <see cref="ICommand{TResult}"/>.
///     To implement a <see cref="IRequest{TResult}"/>, use the <see cref="IQuery{TResult}" /> or the <see cref="ICommand{TResult}" /> interfaces.
/// </remarks>
public interface IRequest<out TResult>;
