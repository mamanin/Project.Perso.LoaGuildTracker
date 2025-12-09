using WildGrowth.Core.Mediator.Behaviors.Abstractions;

namespace WildGrowth.Core.Mediator;

/// <summary>
///     Interface for a request that can be handled by a mediator.
/// </summary>
/// <typeparam name="TResult"></typeparam>
/// <remarks>
///     <para>
///         This interfaces should not be implemented directly. Instead, use the <see cref="IQuery{TResult}"/>
///         or the <see cref="ICommand{TResult}"/> interfaces. 
///     </para>
///     <para>
///         This interface is used to configure the <see cref="IPipelineBehavior{TRequest,TResult}"/>, so it can be
///         triggered for <see cref="IQuery{TResult}"/>s and <see cref="ICommand{TResult}"/>s.
///     </para>
/// </remarks>
#pragma warning disable S2326 // Unused type parameters should be removed
public interface IRequest<out TResult>;
#pragma warning restore S2326
