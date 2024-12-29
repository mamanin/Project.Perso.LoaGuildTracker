using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     Represents the request to register a user to a guild.
/// </summary>
public class RegisterToGuildRequest : GuildIdRequest;

/// <summary>
///     Validator for the <see cref="RegisterCharacterToGuildRequest" />.
/// </summary>
public class RegisterToGuildRequestValidator : AbstractValidator<RegisterToGuildRequest>
{
    public RegisterToGuildRequestValidator(
        GuildIdRequestValidator guildIdRequestValidator)
    {
        RuleFor(x => x as GuildIdRequest)
            .SetValidator(guildIdRequestValidator);
    }
}
