using WildGrowth.Application.Behaviors;
using WildGrowth.Core.Mediator;

namespace WildGrowth.Application.Commands.Abstractions;

/// <summary>
///     Commands interface for discord access management-related queue messages.
/// </summary>
/// <typeparam name="TResult"></typeparam>
/// <remarks>
///     Command received from a queue message.
///     Behaved by the <see cref="DiscordAccessManagementBehavior{TCommand,TResult}"/>.
/// </remarks>
public interface IDiscordAccessManagementCommand<out TResult> : ICommand<TResult>
{
    /// <summary>
    ///     Retrieves the pseudo (username) of the user who triggered the event.
    /// </summary>
    /// <returns></returns>
    string? GetUserPseudo();
}
