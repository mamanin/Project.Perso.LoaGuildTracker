using Microsoft.Extensions.DependencyInjection;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Core.Mediator.Buses.Abstractions;

namespace WildGrowth.Core.Mediator.Buses;

/// <summary>
///     Interface for a query bus that allows invoking <see cref="IQuery{TResult}"/> using the registered <see cref="IQueryHandler{TQuery, TResult}"/>.
/// </summary>
public interface IQueryBus
{
    /// <summary>
    ///     Invokes a query of type <typeparamref name="TQuery"/> using the registered <see cref="IQueryHandler{TQuery, TResult}"/>, and returns a result of type <typeparamref name="TResult"/>.
    /// </summary>
    /// <param name="query"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="TQuery"></typeparam>
    /// <typeparam name="TResult"></typeparam>
    /// <returns></returns>
    Task<TResult> InvokeAsync<TQuery, TResult>(TQuery query, CancellationToken cancellationToken = default)
        where TQuery : IQuery<TResult>;
}

/// <summary>
///     Bus for invoking <see cref="IQuery{TResult}"/> using the registered <see cref="IQueryHandler{TQuery, TResult}"/>.
/// </summary>
public class QueryBus : IQueryBus
{
    private readonly IServiceProvider _serviceProvider;

    public QueryBus(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    /// <inheritdoc />
    public Task<TResult> InvokeAsync<TQuery, TResult>(TQuery query, CancellationToken cancellationToken = default)
        where TQuery : IQuery<TResult>
    {
        return _serviceProvider
            .GetServices<IPipelineBehavior<TQuery, TResult>>()
            .Reverse()
            .Aggregate(
                (RequestHandlerDelegate<TResult>)Handler,
                (next, pipeline) => ct => pipeline.HandleAsync(query, next, ct))
            (cancellationToken);

        Task<TResult> Handler(CancellationToken ct = default)
            => _serviceProvider
                .GetRequiredService<IQueryHandler<TQuery, TResult>>()
                .HandleAsync(query, ct);
    }
}
