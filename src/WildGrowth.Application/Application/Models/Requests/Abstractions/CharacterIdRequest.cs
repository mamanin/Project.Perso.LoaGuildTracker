using FluentValidation;

namespace WildGrowth.Application.Models.Requests.Abstractions;

/// <summary>
///     Request that requires a character identifier.
/// </summary>
public abstract class CharacterIdRequest
{
    public Guid CharacterId { get; init; }
}

/// <summary>
///     Validator for the <see cref="CharacterIdRequest"/>.
/// </summary>
public class CharacterIdRequestValidator : AbstractValidator<CharacterIdRequest>
{
    public CharacterIdRequestValidator()
    {
        RuleFor(x => x.CharacterId)
            .NotNull()
            .NotEmpty();
    }
}
