using FluentValidation;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Models.Requests;

/// <summary>
///     Request to register a server to a <see cref="Guild"/> using a shared code.
/// </summary>
public class RegisterServerRequest
{
    public required Guid SharedCode { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterServerRequest"/>.
/// </summary>
public class RegisterServerRequestValidator : AbstractValidator<RegisterServerRequest>
{
    public RegisterServerRequestValidator()
    {
        RuleFor(x => x.SharedCode)
            .NotEmpty();
    }
}
