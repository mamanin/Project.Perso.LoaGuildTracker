using FluentValidation;

namespace WildGrowth.Application.Application.Models.Requests;

/// <summary>
///     Represents the request to create a guild.
/// </summary>
public class CreateGuildRequest
{
    public required string Name { get; init; }
}

/// <summary>
///     Represents the validator for the <see cref="CreateGuildRequest"/>.
/// </summary>
public class CreateGuildRequestValidator : AbstractValidator<CreateGuildRequest>
{
    public CreateGuildRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotNull()
            .NotEmpty()
            .MinimumLength(5);
    }
}
