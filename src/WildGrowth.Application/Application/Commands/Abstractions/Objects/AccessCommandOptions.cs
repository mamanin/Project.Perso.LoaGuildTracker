using WildGrowth.AccessManagement.Types;

namespace WildGrowth.Application.Commands.Abstractions.Objects;

/// <summary>
///     Options for handling the <see cref="IDiscordEnvelopeCommand{TResult}" />.
/// </summary>
public readonly struct AccessCommandOptions
{
    /// <summary>
    ///     Type of action to perform on the ressource.
    /// </summary>
    public ActionType Action { get; init; }

    /// <summary>
    ///     Scope of the ressource to access.
    /// </summary>
    public string Scope { get; init; }

    /// <summary>
    ///     Permissions required to access the ressource.
    /// </summary>
    public IEnumerable<string> Permissions { get; init; }
}
