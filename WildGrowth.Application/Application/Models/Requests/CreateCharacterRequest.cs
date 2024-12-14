using FluentValidation;

namespace WildGrowth.Application.Application.Models.Requests;

public class CreateCharacterRequest
{
    public required string Name { get; set; }
    public required string ClassType { get; init; }
    public required string ILvl { get; set; }
}

public class CreateCharacterRequestValidator : AbstractValidator<CreateCharacterRequest>
{
    public CreateCharacterRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.ClassType)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.ILvl)
            .NotNull()
            .NotEmpty();
    }
}
