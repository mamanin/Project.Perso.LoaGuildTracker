namespace WildGrowth.Core.Mediator.Buses.Abstractions;

/// <summary>
///     Delegate for handling <see cref="IRequest{TResult}"/>.
/// </summary>
/// <typeparam name="TResult"></typeparam>
public delegate Task<TResult> RequestHandlerDelegate<TResult>(CancellationToken ct = default);
