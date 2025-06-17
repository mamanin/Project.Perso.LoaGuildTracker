namespace WildGrowth.Core.Mediator;

/// <summary>
///     Interface for a query that can be handled by a <see cref="IQueryHandler{TQuery,TResult}"/>.
/// </summary>
/// <typeparam name="TResult"></typeparam>
public interface IQuery<out TResult> : IRequest<TResult>;

/// <summary>
///     Interface for a handler that processes a query of type <see cref="IQuery{TResult}"/> and returns a result of type <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="TQuery"></typeparam>
/// <typeparam name="TResult"></typeparam>
public interface IQueryHandler<in TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    /// <summary>
    ///     Handles the specified <see cref="IQuery{TResult}"/> and returns a <typeparamref name="TResult"/>.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
