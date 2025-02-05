using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     Represents the request to register a character to a guild.
/// </summary>
public class RegisterCharacterToGuildRequest : CharacterIdRequest;

/// <summary>
///     Validator for the <see cref="RegisterCharacterToGuildRequest" />.
/// </summary>
public class RegisterCharacterToGuildRequestValidator : AbstractValidator<RegisterCharacterToGuildRequest>
{
    public RegisterCharacterToGuildRequestValidator(
        CharacterIdRequestValidator characterIdRequestValidator)
    {
        RuleFor(x => x as CharacterIdRequest)
            .SetValidator(characterIdRequestValidator);
    }
}
