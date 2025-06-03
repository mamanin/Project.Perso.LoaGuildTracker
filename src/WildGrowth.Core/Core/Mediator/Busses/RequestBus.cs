using Wolverine;

namespace WildGrowth.Core.Mediator.Busses;

/// <summary>
///     Interface for handling requests in a decoupled way.
/// </summary>
public interface IRequestBus
{
    /// <summary>
    ///     Send a query asynchronously to the handler.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> SendQueryAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Send a command asynchronously to the handler.
    /// </summary>
    /// <typeparam name="TResponse"></typeparam>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResponse> SendCommandAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default);
}

/// <summary>
///     Request bus implementation.
/// </summary>
public class RequestBus : IRequestBus
{
    private readonly IMessageBus _messageBus;

    public RequestBus(IMessageBus messageBus)
    {
        _messageBus = messageBus ?? throw new ArgumentNullException(nameof(messageBus));
    }

    /// <inheritdoc />
    public Task<TResponse> SendQueryAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
        => _messageBus.InvokeAsync<TResponse>(query, cancellationToken);

    /// <inheritdoc />
    public Task<TResponse> SendCommandAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
        => _messageBus.InvokeAsync<TResponse>(command, cancellationToken);
}
