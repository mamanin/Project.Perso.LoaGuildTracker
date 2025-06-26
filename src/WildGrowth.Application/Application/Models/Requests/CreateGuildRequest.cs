using FluentValidation;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     The request to create a guild.
/// </summary>
public class CreateGuildRequest
{
    public required string Name { get; init; }
}

/// <summary>
///     Validator for the <see cref="CreateGuildRequest"/>.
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
