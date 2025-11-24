using WildGrowth.AccessManagement.Models;

namespace WildGrowth.Application.Commands.Abstractions.Objects;

/// <summary>
///     Options for handling the <see cref="IDiscordEnvelopeCommand{TResult}" />.
/// </summary>
public readonly struct AccessOptionsObject
{
    /// <summary>
    ///     Type of action to perform on the resource.
    /// </summary>
    public ActionType Action { get; init; }

    /// <summary>
    ///     Permissions required to access the resource.
    /// </summary>
    public IEnumerable<string> Permissions { get; init; }

    /// <summary>
    ///     Delegate to build the access path based on entity relations.
    /// </summary>
    public DiscordEnvelopeCommandPathBuilderDelegate PathBuilder { get; init; }
}

/// <summary>
///     Delegate to build the access path based on entity relations.
/// </summary>
/// <param name="entityRelations">The entity relations object.</param>
/// <returns>The access path as a string.</returns>
public delegate string DiscordEnvelopeCommandPathBuilderDelegate(EntityRelationsObject entityRelations);
