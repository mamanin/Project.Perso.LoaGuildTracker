using MediatR;

namespace WildGrowth.Application.Services;

/// <summary>
///     Interface for handling commands in a decoupled way.
/// </summary>
/// <typeparam name="TResponse"></typeparam>
public interface IQuery<out TResponse>;

/// <summary>
///     Query handler interface for handling request in to <see cref="IQuery{TResponse}" />.
/// </summary>
/// <typeparam name="TQuery">The type of the query.</typeparam>
/// <typeparam name="TResponse">The type of response expected as a result of its processing.</typeparam>
public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    /// <summary>
    ///     Handles the given query.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> HandleAsync(
        TQuery query,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
///     Interface for handling queries in a decoupled way.
/// </summary>
public interface IQueryBus
{
    /// <summary>
    ///     Send a query asynchronously to the handler.
    /// </summary>
    /// <typeparam name="TResponse" />
    /// <typeparam name="TQuery"></typeparam>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> SendQueryAsync<TQuery, TResponse>(
        TQuery query,
        CancellationToken cancellationToken = default
    )
        where TQuery : IQuery<TResponse>;
}

/// <summary>
///     Interface for handling commands in a decoupled way.
/// </summary>
public interface ICommandBus
{
    /// <summary>
    ///     Send a command asynchronously to the handler.
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task SendCommandAsync<TRequest>(TRequest command, CancellationToken cancellationToken = default) where TRequest : IRequest;

    /// <summary>
    ///     Send a command asynchronously to the handler.
    /// </summary>
    /// <typeparam name="TResponse"></typeparam>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> SendCommandAsync<TResponse>(IRequest<TResponse> command, CancellationToken cancellationToken = default);
}
