using MediatR;
using Microsoft.Extensions.Logging;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Infrastructure.Extensions;

namespace WildGrowth.Infrastructure.Infrastructure;

/// <summary>
///     Unit of work interface for flushing to the database all pending changes.
/// </summary>
public interface IUnitOfWorkHandler : IDisposable
{
    /// <summary>
    ///     Save all changes tracked by the unit of work context and publish <see cref="IDomainEvent" /> generated in the unit of work scope.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<int> SaveChangesAndPublishEventsAsync(CancellationToken cancellationToken = default);
}

/// <summary>
///     Implementation of the UnitOfWork pattern in top of the MediatR bus pipeline.
///     https://www.martinfowler.com/eaaCatalog/unitOfWork.html
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<UnitOfWorkBehavior<TRequest, TResponse>> _logger;
    private readonly IUnitOfWorkHandler _unitOfWork;

    /// <summary>
    ///     Obtain a new instance of <see cref="UnitOfWorkBehavior{TRequest, TResponse}" />.
    /// </summary>
    /// <param name="unitOfWorkHandler"></param>
    /// <param name="logger"></param>
    /// <exception cref="ArgumentException"></exception>
    public UnitOfWorkBehavior(
        IUnitOfWorkHandler unitOfWorkHandler,
        ILogger<UnitOfWorkBehavior<TRequest, TResponse>> logger
    )
    {
        _unitOfWork = unitOfWorkHandler ?? throw new ArgumentException(nameof(IUnitOfWorkHandler));
        _logger = logger ?? throw new ArgumentException(nameof(ILogger));
    }

    /// <summary>
    ///     Handle the request.
    ///     Flushing and publishing domain events after the request has been handled in the first place.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <param name="next"></param>
    /// <returns></returns>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken = default
    )
    {
        var response = await next();
        _logger.DebugSavingChanges();
        await _unitOfWork.SaveChangesAndPublishEventsAsync(cancellationToken);
        return response;
    }
}
