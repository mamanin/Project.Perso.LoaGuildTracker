using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to update the user characters preferences.
/// </summary>
public class UpdateUserCharactersPreferencesCommand : InjectableObjectIdRequest, IRequest<Unit>
{
    [FromBody]
    public required UpdateCharactersPreferencesRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateUserCharactersPreferencesCommand" />.
/// </summary>
public class UpdateUserCharactersPreferencesCommandValidator : AbstractValidator<UpdateUserCharactersPreferencesCommand>
{
    public UpdateUserCharactersPreferencesCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="UpdateUserCharactersPreferencesCommand" />.
/// </summary>
public class UpdateUserCharactersPreferencesCommandHandler : IRequestHandler<UpdateUserCharactersPreferencesCommand, Unit>
{
    public Task<Unit> Handle(UpdateUserCharactersPreferencesCommand request, CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
