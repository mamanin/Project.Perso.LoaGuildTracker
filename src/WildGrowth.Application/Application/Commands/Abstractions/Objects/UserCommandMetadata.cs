using FluentValidation;
using WildGrowth.BusinessEvents.Objects;

namespace WildGrowth.Application.Commands.Abstractions.Objects;

/// <summary>
///     User metadata for handling the <see cref="IDiscordEnvelopeCommand{TResult}" />.
/// </summary>
public readonly struct UserCommandMetadata
{
    /// <summary>
    ///     Identifier of the user.
    /// </summary>
    public string Id { get; init; }

    /// <summary>
    ///     Name of the user.
    /// </summary>
    public string Name { get; init; }

    /// <summary>
    ///     Gets the business event metadata.
    /// </summary>
    /// <returns></returns>
    public UserMetadata GetMetadata()
        => new()
        {
            Id = Id,
            Name = Name,
        };
}

/// <summary>
///     Validator for the <see cref="UserCommandMetadata"/>.
/// </summary>
public class UserCommandMetadataValidator : AbstractValidator<UserCommandMetadata>
{
    public UserCommandMetadataValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();
    }
}
