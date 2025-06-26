using FluentValidation;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     The request to update a character.
/// </summary>
public class UpdateCharacterRequest
{
    public required string ILvl { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateCharacterRequest"/>.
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
