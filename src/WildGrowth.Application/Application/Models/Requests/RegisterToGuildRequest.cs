using FluentValidation;

namespace WildGrowth.Application.Application.Models.Requests;

/// <summary>
///     Represents the request to register a user to a guild.
/// </summary>
public class RegisterToGuildRequest
{
    public required Guid SharedCode { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterCharacterToGuildRequest" />.
/// </summary>
public class RegisterToGuildRequestValidator : AbstractValidator<RegisterToGuildRequest>
{
    public RegisterToGuildRequestValidator()
    {
        RuleFor(x => x.SharedCode)
            .NotNull()
            .NotEmpty();
    }
}
