namespace WildGrowth.Core.Mediator;

/// <summary>
///     Represents the default query that can be handled by the mediator.
/// </summary>
/// <remarks>
///     Use this interface for configuring the mediator to handle default queries.
///     To implement a query, use the <see cref="IQuery{TResult}" /> interface.
/// </remarks>
public interface IQuery : IRequest;

/// <summary>
///     Represents a query that can be handled by the mediator.
/// </summary>
/// <typeparam name="TResult"></typeparam>
public interface IQuery<out TResult>;

/// <summary>
///     Represents the default handler for a query.
/// </summary>
/// <remarks>
///     Use this interface for configuring the mediator.
///     To implement a query handler, use the <see cref="IQueryHandler{TQuery, TResult}" /> interface.
/// </remarks>
public interface IQueryHandler;

/// <summary>
///     Represents a handler for a query.
/// </summary>
/// <typeparam name="TQuery"></typeparam>
/// <typeparam name="TResult"></typeparam>
public interface IQueryHandler<in TQuery, TResult> : IQueryHandler
    where TQuery : IQuery<TResult>
{
    /// <summary>
    ///     Handles the query and returns a result.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
