using WildGrowth.Core.Mediator.Buses.Abstractions;

namespace WildGrowth.Core.Mediator.Behaviors.Abstractions;

/// <summary>
///     Interface for pipeline behaviors.
/// </summary>
public interface IPipelineBehavior;

/// <summary>
///     Interface for <see cref="IPipelineBehavior"/> that handle <see cref="IRequest{TResult}"/> and return <see cref="TRequest"/>.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResult"></typeparam>
/// <remarks>
///     This is recommended to implement the <see cref="PipelineBehavior{TRequest,TResult}"/> abstract class instead
///     of this interface directly. By doing so, you can take advantage of the default implementations for the
///     <see cref="PipelineBehavior{TRequest,TResult}.BeforeAsync"/>, <see cref="PipelineBehavior{TRequest,TResult}.AfterAsync"/>
///     and <see cref="PipelineBehavior{TRequest,TResult}.OnErrorAsync"/> methods, in your pipeline behavior.
/// </remarks>
internal interface IPipelineBehavior<in TRequest, TResult> : IPipelineBehavior
    where TRequest : IRequest<TResult>
{
    /// <summary>
    ///     Handle the request in the pipeline.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="next"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<TResult> HandleAsync(
        TRequest request,
        RequestHandlerDelegate<TResult> next,
        CancellationToken cancellationToken = default);
}

/// <summary>
///     Base class for <see cref="IPipelineBehavior"/>s that handle <see cref="IRequest{TResult}"/> and return <see cref="TResult"/>.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResult"></typeparam>
public abstract class PipelineBehavior<TRequest, TResult> : IPipelineBehavior<TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    /// <inheritdoc />
    public async Task<TResult> HandleAsync(
        TRequest request,
        RequestHandlerDelegate<TResult> next,
        CancellationToken cancellationToken = default)
    {
        await BeforeAsync(request, cancellationToken);

        TResult result;

        try
        {
            result = await next(cancellationToken);

            await AfterAsync(request, result, cancellationToken);
        }
        catch (Exception ex)
        {
            await OnErrorAsync(request, ex, cancellationToken);
            throw;
        }

        return result;
    }

    /// <summary>
    ///     Invoked before the <see cref="IRequest{TResult}"/> is handled.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected virtual ValueTask BeforeAsync(
        TRequest request,
        CancellationToken cancellationToken = default)
        => ValueTask.CompletedTask;

    /// <summary>
    ///     Invoked after the <see cref="IRequest{TResult}"/> is handled successfully.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="result"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected virtual ValueTask AfterAsync(
        TRequest request,
        TResult result,
        CancellationToken cancellationToken = default)
        => ValueTask.CompletedTask;

    /// <summary>
    ///     Invoked when an error occurs while handling the <see cref="IRequest{TResult}"/>.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="exception"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    protected virtual ValueTask OnErrorAsync(
        TRequest request,
        Exception exception,
        CancellationToken cancellationToken = default)
        => ValueTask.CompletedTask;
}
