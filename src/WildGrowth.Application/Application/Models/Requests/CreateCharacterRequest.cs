using FluentValidation;
using WildGrowth.Repositories.Configurations;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     Represents the request to create a character.
/// </summary>
public class CreateCharacterRequest
{
    public required string Name { get; init; }
    public required string ClassType { get; init; }
    public required string ILvl { get; init; }
}

/// <summary>
///     Represents the validator for the <see cref="CreateCharacterRequest" />.
/// </summary>
public class CreateCharacterRequestValidator : AbstractValidator<CreateCharacterRequest>
{
    public CreateCharacterRequestValidator(IClassRepository classRepository)
    {
        RuleFor(x => x.Name)
            .NotNull()
            .NotEmpty()
            .Matches("^[a-zA-Z]+$");

        RuleFor(x => x.ClassType)
            .NotNull()
            .NotEmpty()
            .MustAsync(classRepository.ExistsAsync);

        RuleFor(x => x.ILvl)
            .NotNull()
            .NotEmpty()
            .Must(x => float.TryParse(x, out _));
    }
}
