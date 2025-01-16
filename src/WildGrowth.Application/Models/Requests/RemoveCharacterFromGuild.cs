using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     Represents the request to remove a character from a guild.
/// </summary>
public class RemoveCharacterFromGuildRequest : CharacterIdRequest;

/// <summary>
///     Validator for the <see cref="RemoveCharacterFromGuildRequest" />.
/// </summary>
public class RemoveCharacterFromGuildRequestValidator : AbstractValidator<RemoveCharacterFromGuildRequest>
{
    public RemoveCharacterFromGuildRequestValidator(
        CharacterIdRequestValidator characterIdRequestValidator)
    {
        RuleFor(x => x as CharacterIdRequest)
            .SetValidator(characterIdRequestValidator);
    }
}
