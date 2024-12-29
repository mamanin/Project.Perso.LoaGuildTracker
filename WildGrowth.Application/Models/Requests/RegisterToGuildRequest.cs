using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     Represents the request to register a user to a guild.
/// </summary>
public class RegisterToGuildRequest
{
    public required Guid Code { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterCharacterToGuildRequest" />.
/// </summary>
public class RegisterToGuildRequestValidator : AbstractValidator<RegisterToGuildRequest>
{
    public RegisterToGuildRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotNull()
            .NotEmpty();
    }
}
