using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Infrastructure.Behaviors;

/// <summary>
///     Unit of work interface for publishing all the <see cref="IDomainEvent" />.
/// </summary>
public interface IUnitOfWorkTableBehavior
{
    /// <summary>
    ///     Publish <see cref="IDomainEvent" /> generated in the unit of work scope.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task SaveChangesAndPublishEventsAsync(CancellationToken cancellationToken = default);
}

// /// <summary>
// ///     Implementation of the UnitOfWork pattern in top of the MediatR bus pipeline handling the table changes.
// ///     https://www.martinfowler.com/eaaCatalog/unitOfWork.html
// /// </summary>
// /// <typeparam name="TRequest"></typeparam>
// /// <typeparam name="TResponse"></typeparam>
// public class UnitOfWorkTableBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
//     where TRequest : IRequest<TResponse>
// {
//     private readonly ILogger<UnitOfWorkTableBehavior<TRequest, TResponse>> _logger;
//     private readonly IUnitOfWorkTableBehavior _unitOfWork;
//
//     /// <summary>
//     ///     Obtain a new instance of <see cref="UnitOfWorkTableBehavior{TRequest,TResponse}" />.
//     /// </summary>
//     /// <param name="unitOfWorkTableBehavior"></param>
//     /// <param name="logger"></param>
//     /// <exception cref="ArgumentException"></exception>
//     public UnitOfWorkTableBehavior(
//         IUnitOfWorkTableBehavior unitOfWorkTableBehavior,
//         ILogger<UnitOfWorkTableBehavior<TRequest, TResponse>> logger)
//     {
//         _unitOfWork = unitOfWorkTableBehavior ?? throw new ArgumentNullException(nameof(unitOfWorkTableBehavior));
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
