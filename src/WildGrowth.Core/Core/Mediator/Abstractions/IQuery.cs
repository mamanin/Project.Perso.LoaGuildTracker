using WildGrowth.Core.Mediator.Busses;

namespace WildGrowth.Core.Mediator.Abstractions;

/// <summary>
///     Represents a query that can be handled by the <see cref="RequestBus"/>.
/// </summary>
/// <typeparam name="TResult"></typeparam>
public interface IQuery<out TResult> : IRequest<TResult>;

/// <summary>
///     Represents the default handler for a query.
/// </summary>
/// <remarks>
///     This interface is used for configuring the <see cref="Wolverine"/>.
///     To implement a <see cref="IQuery{TResult}"/> handler, use the <see cref="IQueryHandler{TQuery, TResult}" /> interface.
/// </remarks>
public interface IQueryHandler;

/// <summary>
///     Represents a handler for a query.
/// </summary>
/// <typeparam name="TQuery"></typeparam>
/// <typeparam name="TResult"></typeparam>
/// TODO: remark on wolverine workflow
public interface IQueryHandler<in TQuery, TResult> : IQueryHandler
    where TQuery : IQuery<TResult>
{
    /// <summary>
    ///     Handles the <see cref="IQuery{TResult}"/> and returns a result.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
