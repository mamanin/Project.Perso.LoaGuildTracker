using FluentValidation;
using WildGrowth.BusinessEvents.Objects;

namespace WildGrowth.Application.Commands.Abstractions.Objects;

/// <summary>
///     Discord metadata for handling the <see cref="IDiscordEnvelopeCommand{TResult}" />.
/// </summary>
public readonly struct DiscordCommandMetadata
{
    /// <summary>
    ///     The target server ID.
    /// </summary>
    public string ServerId { get; init; }

    /// <summary>
    ///     The target channel ID.
    /// </summary>
    public string ChannelId { get; init; }

    /// <summary>
    ///     The target message ID.
    /// </summary>
    public string MessageId { get; init; }

    /// <summary>
    ///     Gets the business event metadata.
    /// </summary>
    /// <returns></returns>
    public DiscordMetadata GetMetadata()
        => new()
        {
            ServerId = ServerId,
            ChannelId = ChannelId,
            MessageId = MessageId
        };
}

/// <summary>
///     Validator for the <see cref="DiscordCommandMetadata"/>.
/// </summary>
public class DiscordCommandMetadataValidator : AbstractValidator<DiscordCommandMetadata>
{
    public DiscordCommandMetadataValidator()
    {
        RuleFor(x => x.ServerId)
            .NotEmpty();

        RuleFor(x => x.ChannelId)
            .NotEmpty();

        RuleFor(x => x.MessageId)
            .NotEmpty();
    }
}
