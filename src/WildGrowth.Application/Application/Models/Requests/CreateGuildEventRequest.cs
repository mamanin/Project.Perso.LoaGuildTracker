using FluentValidation;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     The request to create a guild event.
/// </summary>
public class CreateGuildEventRequest
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public DateTimeOffset Date { get; init; }
}

/// <summary>
///     Validator for the <see cref="CreateGuildEventRequest"/>.
/// </summary>
public class CreateGuildEventRequestValidator : AbstractValidator<CreateGuildEventRequest>
{
    public CreateGuildEventRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.Date)
            .GreaterThan(DateTimeOffset.UtcNow.AddMinutes(5));
    }
}
