using MediatR;
using Microsoft.Extensions.Logging;
using WildGrowth.Domain.Domain.Events.Abstractions;
using WildGrowth.Infrastructure.Extensions;

namespace WildGrowth.Infrastructure.Infrastructure;

/// <summary>
///     Unit of work interface for flushing to the database all pending changes and publishing all the <see cref="IDomainEvent" />.
/// </summary>
public interface IUnitOfWorkApplicationBehavior : IDisposable
{
    /// <summary>
    ///     Save all changes tracked by the unit of work context and publish <see cref="IDomainEvent" /> generated in the unit of work scope.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<int> SaveChangesAndPublishEventsAsync(CancellationToken cancellationToken = default);
}

/// <summary>
///     Implementation of the UnitOfWork pattern in top of the MediatR bus pipeline handling the application changes.
///     https://www.martinfowler.com/eaaCatalog/unitOfWork.html
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class UnitOfWorkApplicationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<UnitOfWorkApplicationBehavior<TRequest, TResponse>> _logger;
    private readonly IUnitOfWorkApplicationBehavior _unitOfWork;

    /// <summary>
    ///     Obtain a new instance of <see cref="UnitOfWorkApplicationBehavior{TRequest,TResponse}" />.
    /// </summary>
    /// <param name="iUnitOfWorkApplicationBehavior"></param>
    /// <param name="logger"></param>
    /// <exception cref="ArgumentException"></exception>
    public UnitOfWorkApplicationBehavior(
        IUnitOfWorkApplicationBehavior iUnitOfWorkApplicationBehavior,
        ILogger<UnitOfWorkApplicationBehavior<TRequest, TResponse>> logger
    )
    {
        _unitOfWork = iUnitOfWorkApplicationBehavior ?? throw new ArgumentException(nameof(IUnitOfWorkApplicationBehavior));
        _logger = logger ?? throw new ArgumentException(nameof(ILogger));
    }

    /// <summary>
    ///     Handle the request.
    ///     Flushing and publishing <see cref="DomainEvent"/> after the request has been handled in the first place.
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
        _logger.DebugPublishingDomainEvents();
        await _unitOfWork.SaveChangesAndPublishEventsAsync(cancellationToken);
        return response;
    }
}
