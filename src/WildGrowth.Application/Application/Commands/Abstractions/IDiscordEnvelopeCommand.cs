using System.Text.Json.Serialization;
using WildGrowth.Application.Behaviors;
using WildGrowth.Application.Commands.Abstractions.Objects;
using WildGrowth.BusinessEvents.Objects;

namespace WildGrowth.Application.Commands.Abstractions;

/// <summary>
///     Commands interface for discord-related queue messages.
/// </summary>
/// <typeparam name="TResult"></typeparam>
/// <remarks>
///     Command received from a queue message.
///     Behaved by the <see cref="DiscordEnvelopeBehavior{TCommand, TResult}"/> and by the <see cref="DiscordAccessManagementBehavior{TCommand,TResult}"/>
/// </remarks>
public interface IDiscordEnvelopeCommand<out TResult> : IQueueMessageCommand<TResult>
    where TResult : DiscordResult
{
    /// <summary>
    ///     Access options to access ressource.
    /// </summary>
    AccessOptionsObject AccessOption { get; }

    /// <summary>
    ///     Discord metadata for routing the event.
    /// </summary>
    DiscordMetadataObject DiscordMetadata { get; init; }

    /// <summary>
    ///     Metadata about the user who triggered the event.
    /// </summary>
    UserMetadataObject UserMetadata { get; init; }

    /// <summary>
    ///     Entity relations for the command.
    /// </summary>
    /// <remarks>
    ///     Injected in the <see cref="DiscordEntityRelationsBehavior{TCommand,TResult}"/>.
    /// </remarks>
    [JsonIgnore]
    EntityRelationsObject EntityRelations { get; init; }
}
