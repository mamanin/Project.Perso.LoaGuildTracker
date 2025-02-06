using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace WildGrowth.Application;

/// <summary>
///     Query bus implementation.
/// </summary>
public class QueryBus : IQueryBus
{
    private readonly IServiceProvider _serviceProvider;

    public QueryBus(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <summary>
    ///     Send query to the handler.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TQuery"></typeparam>
    /// <typeparam name="TResponse"></typeparam>
    /// <returns></returns>
    public Task<TResponse> SendQueryAsync<TQuery, TResponse>(TQuery query, CancellationToken cancellationToken = default)
        where TQuery : IQuery<TResponse>
        => _serviceProvider
            .GetRequiredService<IQueryHandler<TQuery, TResponse>>()
            .HandleAsync(
                query,
                cancellationToken);
}

/// <summary>
///     Command bus implementation.
/// </summary>
public class CommandBus : ICommandBus
{
    private readonly ISender _sender;

    public CommandBus(ISender sender)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }

    /// <summary>
    ///     Send command to the handler without response.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TCommand"></typeparam>
    /// <returns></returns>
    public Task SendCommandAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : IRequest
        => _sender.Send(command, cancellationToken);

    /// <summary>
    ///     Send command to the handler with response.
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TCommand"></typeparam>
    /// <returns></returns>
    public Task<TCommand> SendCommandAsync<TCommand>(IRequest<TCommand> command, CancellationToken cancellationToken = default)
        => _sender.Send(command, cancellationToken);
}
