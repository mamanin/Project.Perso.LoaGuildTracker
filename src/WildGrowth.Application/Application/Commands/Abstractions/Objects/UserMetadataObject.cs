using FluentValidation;
using WildGrowth.BusinessEvents.Objects;

namespace WildGrowth.Application.Commands.Abstractions.Objects;

/// <summary>
///     User metadata for handling the <see cref="IDiscordEnvelopeCommand{TResult}" />.
/// </summary>
public readonly struct UserMetadataObject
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
///     Validator for the <see cref="UserMetadataObject"/>.
/// </summary>
public class UserMetadataObjectValidator : AbstractValidator<UserMetadataObject>
{
    public UserMetadataObjectValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty();
    }
}
