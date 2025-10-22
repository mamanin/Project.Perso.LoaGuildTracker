using FluentValidation;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     The request to register a character to a guild.
/// </summary>
public class RegisterCharacterToGuildRequest
{
    public Guid CharacterId { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterCharacterToGuildRequest"/>.
/// </summary>
public class RegisterCharacterToGuildRequestValidator : AbstractValidator<RegisterCharacterToGuildRequest>
{
    public RegisterCharacterToGuildRequestValidator()
    {
        RuleFor(x => x.CharacterId)
            .NotEmpty();
    }
}
