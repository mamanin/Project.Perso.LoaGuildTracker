using FluentValidation;

namespace WildGrowth.Application.Application.Models.Requests;

/// <summary>
///     Represents the request to update a character.
/// </summary>
public class UpdateCharacterRequest
{
    public required string ILvl { get; init; }
}

/// <summary>
///     Represents the validator for the <see cref="UpdateCharacterRequest"/>.
/// </summary>
public class UpdateCharacterRequestValidator : AbstractValidator<UpdateCharacterRequest>
{
    public UpdateCharacterRequestValidator()
    {
        RuleFor(x => x.ILvl)
            .NotNull()
            .NotEmpty();
    }
}
