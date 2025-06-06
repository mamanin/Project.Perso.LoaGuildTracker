using WildGrowth.Core.Mediator.Abstractions;
using Wolverine.Runtime.Handlers;

namespace WildGrowth.Core.Mediator.Extensions;

/// <summary>
///     Extensions for <see cref="Wolverine"/> messages as <see cref="IQuery{TResult}"/>,
///     <see cref="ICommand{TResult}"/>, <see cref="IRequest{TResult}"/>, or <see cref="INotification"/>.
/// </summary>
public static class HandlerChainExtensions
{
    /// <summary>
    ///     Checks if the message implements a specific generic interface.
    /// </summary>
    /// <param name="chain"></param>
    /// <param name="contract"></param>
    /// <returns></returns>
    public static bool IsInstanceOf(this HandlerChain chain, Type contract)
        => chain.MessageType.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == contract);
}
