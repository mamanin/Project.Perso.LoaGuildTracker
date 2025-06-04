using WildGrowth.Core.Mediator.Abstractions;

namespace WildGrowth.Core.Mediator.Extensions;

/// <summary>
///     Extensions for <see cref="Wolverine"/> messages as <see cref="IQuery{TResult}"/>,
///     <see cref="ICommand{TResult}"/>, <see cref="IRequest{TResult}"/>, or <see cref="INotification"/>.
/// </summary>
public static class MessageExtensions
{
    /// <summary>
    ///     Checks if the type is a <see cref="IQuery{TResult}"/>.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public static bool IsQuery(this Type type)
        => type.IsInstanceOf(typeof(IQuery<>));

    /// <summary>
    ///     Checks if the type is a <see cref="ICommand{TResult}"/>.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public static bool IsCommand(this Type type)
        => type.IsInstanceOf(typeof(ICommand<>));

    /// <summary>
    ///     Checks if the type is a <see cref="IRequest{TResult}"/>.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public static bool IsRequest(this Type type)
        => type.IsInstanceOf(typeof(IRequest<>));

    /// <summary>
    ///     Checks if the type is a <see cref="INotification"/>.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public static bool IsNotification(this Type type)
        => type.IsInstanceOf(typeof(INotification));

    /// <summary>
    ///     Checks if the type implements a specific generic interface.
    /// </summary>
    /// <param name="type"></param>
    /// <param name="contract"></param>
    /// <returns></returns>
    private static bool IsInstanceOf(this Type type, Type contract)
        => type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == contract);
}
