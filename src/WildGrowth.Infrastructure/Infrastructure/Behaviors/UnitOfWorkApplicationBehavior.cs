using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Infrastructure.Behaviors;

/// <summary>
///     Unit of work interface for flushing to the database all pending changes and publishing all the
///     <see cref="IDomainEvent" />.
/// </summary>
public interface IUnitOfWorkApplicationBehavior : IDisposable
{
    /// <summary>
    ///     Save all changes tracked by the unit of work context and publish <see cref="IDomainEvent" /> generated in the unit
    ///     of work scope.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<int> SaveChangesAndPublishEventsAsync(CancellationToken cancellationToken = default);
}

// /// <summary>
// ///     Implementation of the UnitOfWork pattern in top of the MediatR bus pipeline handling the application changes.
// ///     https://www.martinfowler.com/eaaCatalog/unitOfWork.html
// /// </summary>
// /// <typeparam name="TRequest"></typeparam>
// /// <typeparam name="TResponse"></typeparam>
// public class UnitOfWorkApplicationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
//     where TRequest : IRequest<TResponse>
// {
//     private readonly ILogger<UnitOfWorkApplicationBehavior<TRequest, TResponse>> _logger;
//     private readonly IUnitOfWorkApplicationBehavior _unitOfWork;
//
//     /// <summary>
//     ///     Obtain a new instance of <see cref="UnitOfWorkApplicationBehavior{TRequest,TResponse}" />.
//     /// </summary>
//     /// <param name="unitOfWorkApplicationBehavior"></param>
//     /// <param name="logger"></param>
//     /// <exception cref="ArgumentException"></exception>
//     public UnitOfWorkApplicationBehavior(
//         IUnitOfWorkApplicationBehavior unitOfWorkApplicationBehavior,
//         ILogger<UnitOfWorkApplicationBehavior<TRequest, TResponse>> logger)
//     {
//         _unitOfWork = unitOfWorkApplicationBehavior ?? throw new ArgumentNullException(nameof(unitOfWorkApplicationBehavior));
//         _logger = logger ?? throw new ArgumentNullException(nameof(logger));
//     }
//
//     /// <summary>
//     ///     Handle the request.
//     ///     Flushing and publishing <see cref="DomainEvent"/> after the request has been handled in the first place.
//     /// </summary>
//     /// <param name="request"></param>
//     /// <param name="cancellationToken"></param>
//     /// <param name="next"></param>
//     /// <returns></returns>
//     public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken = default)
//     {
//         var response = await next();
//         _logger.DebugSavingChanges();
//         _logger.DebugPublishingDomainEvents();
//         await _unitOfWork.SaveChangesAndPublishEventsAsync(cancellationToken);
//         return response;
//     }
// }
