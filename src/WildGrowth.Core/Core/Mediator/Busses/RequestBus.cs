using WildGrowth.Core.Mediator.Abstractions;
using Wolverine;

namespace WildGrowth.Core.Mediator.Busses;

/// <summary>
///     Interface for handling <see cref="IRequest{TResult}"/> in a decoupled way.
/// </summary>
public interface IRequestBus
{
    /// <summary>
    ///     Send a query asynchronously to the handler.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> InvokeAsync<TResult>(IRequest<TResult> request, CancellationToken cancellationToken = default);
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
    public Task<TResult> InvokeAsync<TResult>(IRequest<TResult> request, CancellationToken cancellationToken = default)
        => _messageBus.InvokeAsync<TResult>(request, cancellationToken);
}
