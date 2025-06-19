using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Core.Mediator.Services;

namespace WildGrowth.Core.Mediator.Behaviors;

/// <summary>
///     Behavior that logs the processing of a request.
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class RequestLoggerBehavior<TRequest, TResult> : PipelineBehavior<TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    private readonly ILoggerService _loggerService;

    public RequestLoggerBehavior(ILoggerService loggerService)
    {
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
    }

    /// <inheritdoc />
    protected override ValueTask BeforeAsync(TRequest request, CancellationToken cancellationToken = default)
    {
        _loggerService.LogStarting<TRequest>();
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    protected override ValueTask AfterAsync(
        TRequest request,
        TResult result,
        CancellationToken cancellationToken = default)
    {
        _loggerService.LogSuccess<TRequest>();
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    protected override ValueTask OnErrorAsync(
        TRequest request,
        Exception exception,
        CancellationToken cancellationToken = default)
    {
        _loggerService.LogError<TRequest>(exception);
        return ValueTask.CompletedTask;
    }
}
